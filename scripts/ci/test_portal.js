const {test} = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');

function portal(fetch) {
  const storage = new Map();
  const handlers = {};
  let nextId = 0;
  let fields = {pagador: 'conta-a', recebedor: 'conta-b', valor: '80,00'};
  const transfer = {
    addEventListener: (_, handler) => { handlers.submit = handler; },
    querySelector: () => ({disabled: false})
  };
  const elements = {
    '#transfer': transfer,
    '#lookup': {elements: {id: {}}, addEventListener() {}},
    '#submission': {}, '#state': {}, '#receipt': {}
  };
  const sessionStorage = {
    getItem: key => storage.get(key) ?? null,
    setItem: (key, value) => storage.set(key, value),
    removeItem: key => storage.delete(key)
  };
  const context = {
    document: {querySelector: key => elements[key]}, sessionStorage, fetch,
    FormData: class { get(key) { return fields[key]; } },
    crypto: {randomUUID: () => `intent-${++nextId}`}
  };
  vm.runInNewContext(fs.readFileSync('src/Pix.Psp/wwwroot/portal.js', 'utf8'), context);
  return {context, sessionStorage, submit: () => handlers.submit({preventDefault() {}}),
    setAmount: value => { fields = {...fields, valor: value}; }};
}

test('an unresolved payment keeps its key across another attempted payment', async () => {
  const accepted = new Map();
  const keys = [];
  let attempt = 0;
  const app = portal(async (_url, request) => {
    const key = request.headers['Idempotency-Key'];
    keys.push(key);
    attempt++;
    if (attempt === 2) throw new Error('second payment did not reach the server');
    if (!accepted.has(key)) accepted.set(key, JSON.parse(request.body));
    if (attempt === 1) throw new Error('response lost after commit');
    return {ok: true, json: async () => ({paymentId: key})};
  });

  await app.submit();
  app.setAmount('90,00');
  await app.submit();
  app.setAmount('80,00');
  await app.submit();

  assert.equal(keys[0], keys[2]);
  assert.notEqual(keys[0], keys[1]);
  assert.equal(accepted.size, 1);
  const pending = JSON.parse(app.sessionStorage.getItem('pix-open-intent'));
  assert.deepEqual(pending.map(item => item.key), [keys[1]]);
});

test('an unresolved intent saved by the previous portal version keeps its key', () => {
  const app = portal(() => {});
  app.sessionStorage.setItem('pix-open-intent', JSON.stringify({signature: 'old', key: 'old-key'}));
  assert.equal(app.context.loadIntent('old'), 'old-key');
  app.context.loadIntent('other');
  assert.equal(app.context.loadIntent('old'), 'old-key');
  app.context.completeIntent('old', 'old-key');
  assert.equal(JSON.parse(app.sessionStorage.getItem('pix-open-intent')).length, 1);
});
