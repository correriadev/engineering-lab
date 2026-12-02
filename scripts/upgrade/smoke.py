#!/usr/bin/env python3
"""Exercise an actual old delivery across an additive migration and binary rollback."""
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import tempfile
import time
import uuid
from urllib.error import URLError
from urllib.request import Request, urlopen

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'artifacts/upgrade/evidence.json'
BASE = os.environ.get('PIX_UPGRADE_BASE_REF', 'b8c09a1bd25ea2476658002e7f5e58f6c52542b0')
run_id = uuid.uuid4().hex[:12]
project = 'pix-upgrade-' + run_id
env = os.environ.copy()
env.update(PIX_UPGRADE_SQL_PASSWORD='Lab-Upgrade!' + uuid.uuid4().hex,
           PIX_UPGRADE_BROKER_PASSWORD=uuid.uuid4().hex,
           PIX_UPGRADE_PAUSE_FOR='')
compose = ['docker', 'compose', '-p', project, '-f', str(ROOT / 'scripts/upgrade/compose.yml')]
started = False
images = []
legacy_api = True


def command(args, *, input=None, quiet=False, timeout=600):
    return subprocess.run(args, cwd=ROOT, env=env, text=True, input=input, check=True,
                          stdout=subprocess.PIPE if quiet else None, timeout=timeout).stdout


def dc(*args, input=None, quiet=False, timeout=600):
    return command([*compose, *args], input=input, quiet=quiet, timeout=timeout)


def sql(query):
    return dc('exec', '-T', 'sql', 'sh', '-c',
              'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" exec /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -d Pix -b -h -1 -W -w 4000',
              input='SET NOCOUNT ON;\n' + query, quiet=True, timeout=60).strip()


def wait(read, predicate, description, seconds=120):
    until = time.monotonic() + seconds
    last = None
    while time.monotonic() < until:
        try:
            last = read()
            if predicate(last):
                return last
        except (URLError, OSError, subprocess.CalledProcessError, json.JSONDecodeError) as error:
            last = str(error)
        time.sleep(.5)
    raise AssertionError(f'{description}: timeout; last observation: {last}')


def url(service):
    port = dc('port', service, '8080', quiet=True).strip().rsplit(':', 1)[1]
    return 'http://127.0.0.1:' + port


def http(service, path, payload=None, headers=None):
    request = Request(url(service) + path, data=json.dumps(payload).encode() if payload is not None else None,
                      headers={'Content-Type': 'application/json', **(headers or {})})
    with urlopen(request, timeout=8) as response:
        return json.load(response)


def observe(payment):
    payment = str(uuid.UUID(payment))
    return json.loads(sql(f"""SELECT CAST((SELECT CONVERT(varchar(36),o.EventId) AS eventId,
        IIF(o.PublishedAt IS NULL,0,1) AS published,
        CASE p.Status WHEN 'aceito' THEN 'accepted' WHEN 'liquidado' THEN 'settled' ELSE p.Status END AS status,
        (SELECT COUNT(*) FROM dbo.Ledger l WHERE l.PaymentId=p.PaymentId AND l.Kind='debito' AND l.AmountCents=8000) AS localDebits,
        (SELECT COUNT(*) FROM dbo.Ledger l WHERE l.PaymentId=p.PaymentId) AS localEntries
        FROM dbo.Outbox o JOIN dbo.Payments p ON p.PaymentId=o.PaymentId WHERE p.PaymentId='{payment}'
        FOR JSON PATH, WITHOUT_ARRAY_WRAPPER) AS varchar(2000));"""))


def external(end_to_end):
    path = '/extrato' if legacy_api else '/statement'
    rows = [row for row in http('participant', path) if row['endToEndId'] == end_to_end]
    if legacy_api:
        # The baseline image predates the English HTTP contract.
        return [{'endToEndId': row['endToEndId'], 'payer': row['pagador'],
                 'receiver': row['recebedor'], 'amountCents': row['valorCentavos'],
                 'status': {'liquidado': 'settled'}.get(row['status'], row['status']),
                 'originalEndToEndId': row.get('originalEndToEndId')} for row in rows]
    return rows


def account(payer):
    data = http('psp', ('/contas/' if legacy_api else '/accounts/') + payer)
    keys = ('disponivelCentavos', 'reservadoCentavos', 'debitadoCentavos') if legacy_api else (
        'availableCents', 'reservedCents', 'debitedCents')
    return [data[key] for key in keys]


def submit(payer, receiver, key):
    path = '/pix/pagamentos' if legacy_api else '/pix/payments'
    payload = ({'pagador': payer, 'recebedor': receiver, 'valorCentavos': 8000} if legacy_api else
               {'payer': payer, 'receiver': receiver, 'amountCents': 8000})
    return http('psp', path, payload,
                {'X-Client-Id': payer, 'Idempotency-Key': key})


def seed(payer):
    # Identifiers are generated locally from a hexadecimal UUID.
    assert re.fullmatch(r'upgrade-[0-9a-f]+', payer)
    sql(f"INSERT dbo.Accounts(AccountId,AvailableCents) VALUES ('{payer}',10000);")


def settle(payment, payer, end_to_end):
    state = wait(lambda: observe(payment), lambda x: x['status'] == 'settled' and x['localDebits'] == 1,
                 'local liquidation')
    assert state['published'] == 1 and state['localEntries'] == 1, state
    entries = external(end_to_end)
    assert len(entries) == 1 and entries[0]['amountCents'] == 8000 and entries[0]['status'] == 'settled', entries
    balance = account(payer)
    assert balance == [2000, 0, 8000], balance
    return {'local': state, 'account': balance, 'externalEntries': entries}


def set_images(selected, *, legacy):
    global legacy_api
    legacy_api = legacy
    for service, image in selected.items():
        env['PIX_UPGRADE_' + service.upper() + '_IMAGE'] = image


def build(context, label):
    result = {}
    for service in ('psp', 'worker', 'participant'):
        tag = f'{project}-{label}-{service}:local'
        name = {'psp': 'Psp', 'worker': 'Worker', 'participant': 'Participant'}[service]
        command(['docker', 'build', '-t', tag, '-f', str(context / f'src/Pix.{name}/Dockerfile'), str(context)])
        images.append(tag)
        result[service] = tag
    return result


def main():
    global started
    OUT.unlink(missing_ok=True)
    baseline_sha = command(['git', 'rev-parse', '--verify', BASE + '^{commit}'], quiet=True).strip()
    candidate_sha = command(['git', 'rev-parse', 'HEAD'], quiet=True).strip()
    supplied = [os.environ.get('PIX_' + name.upper() + '_IMAGE', '') for name in ('psp', 'worker', 'participant')]
    if any(supplied) and (not all(supplied) or any(not re.search(r'@sha256:[0-9a-f]{64}$', x) for x in supplied)):
        raise ValueError('Supply all three PIX_{PSP,WORKER,PARTICIPANT}_IMAGE as immutable @sha256 digests, or none')
    with tempfile.TemporaryDirectory(prefix='pix-upgrade-baseline-') as temp:
        # Use the exact commit tree, including its Dockerfiles, rather than the candidate checkout.
        archive = subprocess.Popen(['git', 'archive', baseline_sha], cwd=ROOT, stdout=subprocess.PIPE)
        subprocess.run(['tar', '-x', '-C', temp], stdin=archive.stdout, check=True)
        archive.stdout.close()
        if archive.wait() != 0:
            raise RuntimeError('git archive failed')
        old = build(Path(temp), 'baseline')
    candidate = dict(zip(('psp', 'worker', 'participant'), supplied)) if all(supplied) else build(ROOT, 'candidate')
    set_images(old, legacy=True)
    started = True
    dc('up', '-d', 'sql', 'sql-init', 'redis', 'rabbitmq', 'participant', 'psp')
    wait(lambda: http('psp', '/health/ready'), lambda x: x['status'] == 'ready', 'baseline PSP')
    wait(lambda: http('participant', '/extrato'), lambda x: isinstance(x, list), 'participant')
    suffix = uuid.uuid4().hex
    payer, receiver, key = 'upgrade-' + suffix, 'receiver-' + suffix, 'key-' + suffix
    seed(payer)
    original = submit(payer, receiver, key)
    payment, end_to_end = str(uuid.UUID(original['paymentId'])), original['endToEndId']
    pending = observe(payment)
    assert pending['status'] == 'accepted' and pending['published'] == 0 and pending['localEntries'] == 0, pending
    assert account(payer) == [2000, 8000, 0] and not external(end_to_end)
    env['PIX_UPGRADE_PAUSE_FOR'] = receiver
    dc('up', '-d', '--no-deps', 'worker')
    event = pending['eventId'].lower()
    marker = 'pix_lab_pause_after_external ' + event + ' ' + payment
    wait(lambda: dc('logs', '--no-color', 'worker', quiet=True).lower(), lambda x: marker in x,
         'old worker before broker ACK')
    before = wait(lambda: observe(payment), lambda x: x['published'] == 1, 'baseline publication marker')
    assert before['status'] == 'accepted' and before['localEntries'] == 0, before
    assert account(payer) == [2000, 8000, 0] and len(external(end_to_end)) == 1
    dc('kill', '-s', 'SIGKILL', 'worker')
    migration = (ROOT / 'scripts/upgrade/002_additive.sql').read_text()
    sql(migration)
    sql(migration)  # The deployment can safely retry.
    version = sql("SELECT COUNT(*) FROM dbo.PixSchemaVersion WHERE Version=2; SELECT COL_LENGTH('dbo.Payments','UpgradeNote');")
    assert version.splitlines() == ['1', '256'], version
    assert observe(payment) == before
    env['PIX_UPGRADE_PAUSE_FOR'] = ''
    set_images(candidate, legacy=False)
    dc('up', '-d', '--no-deps', '--force-recreate', 'participant', 'psp')
    wait(lambda: http('psp', '/health/ready'), lambda x: x['status'] == 'ready', 'candidate PSP')
    dc('up', '-d', '--no-deps', '--force-recreate', 'worker')
    wait(lambda: dc('logs', '--no-color', 'worker', quiet=True).lower(),
         lambda x: 'pix_lab_redelivery ' + event in x, 'candidate ACK of old broker event')
    upgraded = settle(payment, payer, end_to_end)
    assert submit(payer, receiver, key)['paymentId'].lower() == payment
    dc('stop', 'worker')

    # A second intent is committed by the candidate and remains pending throughout rollback.
    suffix2 = uuid.uuid4().hex
    payer2, receiver2, key2 = 'upgrade-' + suffix2, 'receiver-' + suffix2, 'key-' + suffix2
    seed(payer2)
    candidate_payment = submit(payer2, receiver2, key2)
    pending_id = str(uuid.UUID(candidate_payment['paymentId']))
    pending_external_id = candidate_payment['endToEndId']
    candidate_pending = observe(pending_id)
    assert candidate_pending['status'] == 'accepted' and candidate_pending['published'] == 0 and candidate_pending['localEntries'] == 0, candidate_pending
    assert account(payer2) == [2000, 8000, 0] and not external(pending_external_id)

    set_images(old, legacy=True)
    dc('up', '-d', '--no-deps', '--force-recreate', 'participant', 'psp')
    wait(lambda: http('psp', '/health/ready'), lambda x: x['status'] == 'ready', 'rolled-back PSP')
    assert submit(payer, receiver, key)['paymentId'].lower() == payment
    assert submit(payer2, receiver2, key2)['paymentId'].lower() == pending_id
    assert observe(pending_id) == candidate_pending
    assert account(payer2) == [2000, 8000, 0] and not external(pending_external_id)
    old_after = settle(payment, payer, end_to_end)
    assert old_after['local']['eventId'].lower() == event
    assert sql("SELECT COUNT(*) FROM dbo.PixSchemaVersion WHERE Version=2; SELECT COL_LENGTH('dbo.Payments','UpgradeNote');").splitlines() == ['1', '256']
    dc('up', '-d', '--no-deps', '--force-recreate', 'worker')
    rollback_pending = settle(pending_id, payer2, pending_external_id)
    assert rollback_pending['local']['eventId'].lower() == candidate_pending['eventId'].lower()

    suffix3 = uuid.uuid4().hex
    payer3, receiver3, key3 = 'upgrade-' + suffix3, 'receiver-' + suffix3, 'key-' + suffix3
    seed(payer3)
    new = submit(payer3, receiver3, key3)
    rollback_new = settle(str(uuid.UUID(new['paymentId'])), payer3, new['endToEndId'])
    evidence = {'baselineCommit': baseline_sha, 'candidateHead': candidate_sha,
                'candidateImages': candidate if all(supplied) else 'local build from checkout (may include uncommitted files)',
                'migration': '002_additive.sql applied twice', 'paymentId': payment, 'endToEndId': end_to_end,
                'eventId': event, 'pendingBeforePublish': pending, 'beforeUpgrade': before,
                'candidateRedeliveredOldEvent': True, 'afterUpgrade': upgraded,
                'afterRollback': old_after,
                'pendingCreatedByCandidate': {'paymentId': pending_id, 'endToEndId': pending_external_id,
                                              'beforeRollback': candidate_pending, 'afterRollback': rollback_pending},
                'newPaymentAfterRollback': rollback_new}
    OUT.parent.mkdir(parents=True, exist_ok=True)
    OUT.write_text(json.dumps(evidence, indent=2) + '\n')
    print('Upgrade and rollback passed; evidence:', OUT, flush=True)


if __name__ == '__main__':
    try:
        main()
    finally:
        if started:
            try:
                dc('down', '-v', '--remove-orphans', timeout=120)
            except Exception as error:
                print('Cleanup failed:', error, file=sys.stderr)
                raise
        if images:
            subprocess.run(['docker', 'image', 'rm', '-f', *images], cwd=ROOT, env=env, check=False,
                           stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
