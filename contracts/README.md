# Contratos HTTP do laboratório Pix

Abra a coleção `bruno/` no Bruno, selecione o ambiente **Local** e execute em ordem. As requisições exercitam a fronteira pública do PSP e os contratos externos do participante e do diretório fictícios. O ambiente local aponta para o PSP em `localhost:5100` e o participante em `localhost:5101`.

A iniciação usa um centavo da conta sintética `conta-b` e a mesma chave de idempotência em cada execução. Os IDs retornados passam para as requisições de repetição e consulta. O pagamento utilizado nos testes diretos do participante tem identidade exclusiva da coleção. A coleção pode ser repetida na mesma instalação.

Na CI, a partir de `contracts/bruno`, execute `bru run --env Local --reporter-junit /caminho/contratos.xml`. A suíte xUnit cobre concorrência, falhas após commit e efeitos nos saldos. Inicialização e configuração da infraestrutura estão no README do repositório.

Na devolução voluntária, `X-Client-Id` identifica o cliente técnico e `X-Receiver-Account` declara, apenas na simulação, a conta recebedora original. A coleção cobre devolução parcial, repetição da mesma operação, valor acumulado acima da liquidação e tentativa por outro titular. A liquidação original conserva sua identidade.

## Entrega assíncrona

O contrato do envelope `pix.liquidacoes` está em [pix-liquidacao.v1.schema.json](events/pix-liquidacao.v1.schema.json). `eventId` identifica uma publicação lógica e deve sobreviver à reentrega. `paymentId` identifica a instrução no PSP. O worker busca no armazenamento o valor, o destino e a identidade da operação externa. O recebimento de uma versão maior desconhecida deve levar à fila de mensagens mortas. As fixtures em [events/fixtures](events/fixtures) representam uma versão histórica, um campo opcional e uma quebra de versão.
