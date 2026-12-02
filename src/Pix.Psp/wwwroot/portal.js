const transfer = document.querySelector('#transfer');
const lookup = document.querySelector('#lookup');
const submission = document.querySelector('#submission');
const state = document.querySelector('#state');
const receipt = document.querySelector('#receipt');
const money = new Intl.NumberFormat('en-US', {style: 'currency', currency: 'BRL'});
const statusLabel = {accepted:'Accepted', reconciling:'Reconciling', settled:'Settled', rejected:'Rejected'};

function pendingIntents() {
  const saved = JSON.parse(sessionStorage.getItem('pix-open-intent') || 'null');
  if (Array.isArray(saved)) return saved;
  // Preserve an unresolved intent created by the previous version of the portal.
  return saved?.signature && saved?.key ? [saved] : [];
}

function loadIntent(signature) {
  const pending = pendingIntents();
  const previous = pending.find(intent => {
    if (intent.signature === signature) return true;
    // Recognize unresolved submissions saved by the previous portal version.
    try {
      const old = JSON.parse(intent.signature);
      const current = JSON.parse(signature);
      return old.pagador === current.payer && old.recebedor === current.receiver && old.valorCentavos === current.amountCents;
    } catch { return false; }
  });
  if (previous) {
    previous.signature = signature;
    sessionStorage.setItem('pix-open-intent', JSON.stringify(pending));
    return previous.key;
  }
  const key = crypto.randomUUID();
  pending.push({signature, key});
  sessionStorage.setItem('pix-open-intent', JSON.stringify(pending));
  return key;
}

function completeIntent(signature, key) {
  const pending = pendingIntents().filter(intent =>
    intent.signature !== signature || intent.key !== key);
  if (pending.length) sessionStorage.setItem('pix-open-intent', JSON.stringify(pending));
  else sessionStorage.removeItem('pix-open-intent');
}

transfer.addEventListener('submit', async event => {
  event.preventDefault();
  const form = new FormData(transfer);
  const raw = form.get('amount').trim();
  if (!/^\d{1,10}(?:[.,]\d{1,2})?$/.test(raw)) {
    submission.textContent = 'Enter a positive amount with up to two decimal places.'; return;
  }
  const [whole, fraction=''] = raw.replace(',', '.').split('.');
  const body = {payer:form.get('payer').trim(),receiver:form.get('receiver').trim(),amountCents:Number(whole)*100+Number(fraction.padEnd(2,'0'))};
  if (!body.amountCents) { submission.textContent = 'The amount must be greater than zero.'; return; }
  const signature = JSON.stringify(body);
  const key = loadIntent(signature);
  const button = transfer.querySelector('button');
  button.disabled = true;
  try {
    const response = await fetch('/pix/payments', {method:'POST',headers:{'Content-Type':'application/json','X-Client-Id':'portal-'+body.payer,'Idempotency-Key':key},body:signature});
    const result = await response.json();
    if (!response.ok) throw new Error(result.code || 'Response unavailable');
    lookup.elements.id.value = result.paymentId;
    submission.textContent = 'Payment accepted. Check its progress below.';
    completeIntent(signature, key);
  } catch (error) { submission.textContent = 'Submission not confirmed. '+error.message; }
  finally { button.disabled = false; }
});

let requestNumber = 0;
lookup.addEventListener('submit', async event => {
  event.preventDefault();
  const version = ++requestNumber;
  const id = lookup.elements.id.value.trim();
  const url = '/pix/payments/'+encodeURIComponent(id);
  receipt.hidden = true; state.textContent = 'Checking…';
  try {
    const response = await fetch(url);
    if (!response.ok) throw new Error(response.status === 404 ? 'Payment not found.' : 'Lookup unavailable.');
    const result = await response.json();
    if (version !== requestNumber) return;
    state.textContent = statusLabel[result.status] || 'Unknown status';
    if (result.status !== 'settled') return;
    const receiptResponse = await fetch(url+'/receipt');
    if (!receiptResponse.ok) throw new Error('Receipt unavailable.');
    const data = await receiptResponse.json();
    if (version !== requestNumber) return;
    document.querySelector('#total').textContent = money.format(data.amountCents/100);
    document.querySelector('#external').textContent = data.endToEndId;
    receipt.hidden = false;
  } catch (error) { if (version === requestNumber) state.textContent = error.message; }
});
