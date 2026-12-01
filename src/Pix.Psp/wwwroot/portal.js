const transfer = document.querySelector('#transfer');
const lookup = document.querySelector('#lookup');
const submission = document.querySelector('#submission');
const state = document.querySelector('#state');
const receipt = document.querySelector('#receipt');
const money = new Intl.NumberFormat('pt-BR', {style: 'currency', currency: 'BRL'});
const statusLabel = {aceito:'Aceito', em_conciliacao:'Em conciliação', liquidado:'Liquidado', rejeitado:'Rejeitado'};

function loadIntent(signature) {
  const previous = JSON.parse(sessionStorage.getItem('pix-open-intent') || 'null');
  if (previous?.signature === signature) return previous.key;
  const key = crypto.randomUUID();
  sessionStorage.setItem('pix-open-intent', JSON.stringify({signature,key}));
  return key;
}

transfer.addEventListener('submit', async event => {
  event.preventDefault();
  const form = new FormData(transfer);
  const raw = form.get('valor').trim();
  if (!/^\d{1,10}(?:[.,]\d{1,2})?$/.test(raw)) {
    submission.textContent = 'Informe um valor positivo com até duas casas decimais.'; return;
  }
  const [whole, fraction=''] = raw.replace(',', '.').split('.');
  const body = {pagador:form.get('pagador').trim(),recebedor:form.get('recebedor').trim(),valorCentavos:Number(whole)*100+Number(fraction.padEnd(2,'0'))};
  if (!body.valorCentavos) { submission.textContent = 'O valor deve ser maior que zero.'; return; }
  const signature = JSON.stringify(body);
  const key = loadIntent(signature);
  const button = transfer.querySelector('button');
  button.disabled = true;
  try {
    const response = await fetch('/pix/pagamentos', {method:'POST',headers:{'Content-Type':'application/json','X-Client-Id':'portal-'+body.pagador,'Idempotency-Key':key},body:signature});
    const result = await response.json();
    if (!response.ok) throw new Error(result.code || 'Resposta indisponível');
    lookup.elements.id.value = result.paymentId;
    submission.textContent = 'Pagamento aceito. Consulte o andamento abaixo.';
    sessionStorage.removeItem('pix-open-intent');
  } catch (error) { submission.textContent = 'Envio sem confirmação. '+error.message; }
  finally { button.disabled = false; }
});

let requestNumber = 0;
lookup.addEventListener('submit', async event => {
  event.preventDefault();
  const version = ++requestNumber;
  const id = lookup.elements.id.value.trim();
  const url = '/pix/pagamentos/'+encodeURIComponent(id);
  receipt.hidden = true; state.textContent = 'Consultando…';
  try {
    const response = await fetch(url);
    if (!response.ok) throw new Error(response.status === 404 ? 'Pagamento não encontrado.' : 'Consulta indisponível.');
    const result = await response.json();
    if (version !== requestNumber) return;
    state.textContent = statusLabel[result.status] || 'Estado desconhecido';
    if (result.status !== 'liquidado') return;
    const receiptResponse = await fetch(url+'/comprovante');
    if (!receiptResponse.ok) throw new Error('Comprovante indisponível.');
    const data = await receiptResponse.json();
    if (version !== requestNumber) return;
    document.querySelector('#total').textContent = money.format(data.valorCentavos/100);
    document.querySelector('#external').textContent = data.endToEndId;
    receipt.hidden = false;
  } catch (error) { if (version === requestNumber) state.textContent = error.message; }
});
