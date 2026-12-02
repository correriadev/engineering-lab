# Plano de estudo · Engineering Lab Pix

O roteiro original define as experiências e seus critérios de aceite. Para localizar os testes implementados, consulte o [catálogo executável](catalogo.md). Para a última execução, abra o relatório do commit no GitHub Actions.

## Um PSP Pix como laboratório

O sample do engineering-lab acompanha uma transferência entre dois participantes fictícios. O aluno inicia um Pix, perde a resposta depois da liquidação e precisa demonstrar o que realmente aconteceu.

### Por que Pix

Investimento em ações também renderia bons exercícios de eventos e concorrência. Seu primeiro fluxo exigiria escolher entre ordens, execuções parciais, posições e cotações. O Pix permite começar com uma pergunta que serve de critério para toda a arquitetura: quantas vezes R$ 80 saíram da conta para atender àquela intenção? Sua experiência com Pix ajuda a julgar o realismo dos testes.

### Contrato do laboratório

| Papéis | Responsabilidade |
|---|---|
| PSP pagador | API interna do sample, contas sintéticas, reserva, razão local, idempotência, consulta de status e conciliação. |
| Contraparte de liquidação | Simulador com armazenamento próprio. Registra o efeito por identidade externa e oferece confirmação, rejeição definitiva, consulta e extrato independente. |
| Diretório simulado | Resolve uma chave fictícia em dados de destino quando escolhido esse meio de iniciação. A primeira jornada também pode usar dados de conta. |
| Canais de estudo | Pagador inicia e acompanha. O operador investiga pendências e compara o registro externo com o razão local. |

### O real e o modelado

O Banco Central opera o SPI para liquidação entre instituições distintas e informa que uma transação liquidada é irrevogável. A API, os estados intermediários, as reservas e os contratos HTTP deste material são decisões do simulador. Os exemplos só usam dados sintéticos.

### O que a edição entrega

Plano de migração e validação, matriz por família e roteiro por capacidade. Os exercícios estão propostos para implementação. A matriz contém 192 verbetes e o roteiro apresenta um contraexemplo específico para cada um.

## Um Pix de R$ 80

A conta A possui R$ 100 disponíveis. A intenção P1 envia R$ 80 a B. Em cada ensaio, o aluno conhece o saldo inicial e pode inspecionar os dois lados da fronteira.

### Sequência e provas

| Momento | O que observar |
|---|---|
| 1 · Aceite local | POST /pix/pagamentos, com chave de idempotência estável. Uma transação SQL cria a intenção, reserva R$ 80 e grava o item da outbox. O contrato proposto devolve 202 e a URL da consulta. Disponível R$ 20. |
| 2 · Envio | Relay publica no broker. O worker usa uma identidade externa estável. O simulador persiste o efeito antes de interromper a resposta e mantém uma consulta por identidade. |
| 3 · Incerteza | Para o PSP, P1 está em conciliação. A reserva continua vinculada a P1. Consultas e retomadas conservam a identidade. O registro externo sabe que o efeito já ocorreu. |
| 4 · Convergência | O conciliador consulta a contraparte e confirma a liquidação. A transação local converte a reserva em débito final. A conta A continua com R$ 20 disponíveis, reserva zero, um débito de R$ 80. O extrato externo contém uma liquidação correspondente. |
| 5 · Variações | Uma rejeição definitiva do simulador libera a reserva e devolve o disponível a R$ 100. Uma devolução total ou parcial pós-liquidação é outra operação, vinculada ao original, com histórico próprio. |

### Identidade

Distinguir a chave HTTP do cliente, o paymentId interno, o endToEndId da transferência e o eventId do envelope. Além disso, traceId serve à observação. Uma cobrança com txid pode ser uma extensão posterior. A mesma transferência pode originar vários eventos legítimos.

### Teste de controle

Com saldo suficiente, duas intenções distintas, de mesmo valor e destino, devem produzir dois pagamentos. A repetição técnica da primeira intenção conserva o efeito único. Reutilizar a mesma chave com conteúdo divergente gera conflito no contrato do sample.

## Um produto, três perfis

A referência começa com módulos .NET de iniciação, saldo, razão e conciliação. Relay, worker e simulador ganham processos distintos nos experimentos cuja prova exige reinício ou isolamento.

### Perfis reproduzíveis

| Perfil | Topologia e pergunta |
|---|---|
| Domínio | xUnit no IDE com relógio controlado. Validar transições, valor, invariantes e direção das dependências sem subir serviços. |
| Distribuído local | Compose ou Testcontainers para SQL Server, RabbitMQ e Redis. Levantar simulador persistente de liquidação e stub HTTP para consultas do diretório. Testar falhas entre processos. |
| Operação | Cluster kind local com API e coletor de telemetria no mesmo Pod. Reiniciar o coletor, observar o alcance da interrupção e contar um auxiliar por réplica. Um Ambassador de saída pode ser estudado num ensaio separado. |

### O estado pertence a quem?

O PSP possui o razão e as reservas. A contraparte possui o resultado da liquidação externa. Projeção, cache e relatório são derivados. Para o cenário de perda da resposta, o teste consulta o extrato independente do simulador e o saldo do PSP. Um mock que devolve o próprio status da API não comprova conciliação.

### Como substituir ReferenceApi

Caracterizar a criação HTTP, persistência, cache com TTL e falha externa do sample de origem. Portar essas capacidades para iniciação, leitura de comprovante e falha do diretório antes do aceite. Para lookup indisponível, testar o erro acordado e ausência de reserva. Para timeout de liquidação após o aceite, testar pendência e conciliação.

### Corte do sample anterior

Reapontar fixtures, coleção Bruno, descoberta de testes e workflows para o host Pix. Retirar as rotas de pedidos quando cada capacidade tiver um teste equivalente no novo domínio. Vincular fundamentos antigos ao módulo Pix e preservar a explicação de cada princípio e GoF.

## Sete ensaios de arquitetura

Para cada falha, execute a variante de referência e a implementação que contém o defeito. O valor didático vem do que os saldos, identificadores e extratos mostram após a recuperação.

### Matriz de falhas

| Padrão | Falha provocada e propriedade observada |
|---|---|
| Outbox | Encerrar o produtor entre commit e publicação. Ao retomar, a mensagem chega ao broker. Na escrita dupla, há um pagamento aceito e nenhum evento recuperável. |
| Inbox e reentrega | Cair depois do commit do consumidor e antes do ACK. O broker pode entregar duas vezes. O efeito financeiro e a marca de consumo devem ser atômicos. |
| Saga e conciliação | Aplicar a mesma interrupção de resposta em dois casos: o parceiro liquidou ou rejeitou. Preservar a reserva na incerteza. Liberá-la somente após rejeição definitiva; converter em débito após confirmação. |
| CQRS e Event Sourcing | Pausar o projetor e demonstrar defasagem no extrato. Numa variante, reconstruir a projeção por replay e comparar com o razão. O replay não faz novo envio financeiro. |
| Bulkhead e contrapressão | Saturar exportações enquanto entram Pix. Medir pagamentos aceitos, p95 e backlog com recursos compartilhados e com limites independentes. |
| Sidecar e Ambassador | Interromper o coletor e medir a lacuna de traces enquanto o razão confirma o resultado. No perfil de proxy de saída, conferir que a soma das tentativas respeita o orçamento global. |
| Liderança e fencing | Pausar o líder, deixar o segundo assumir e retomar o primeiro. O armazenamento deve rejeitar a escrita com o token obsoleto. |

### Devolução e corrida

Após liquidar R$ 80, concorrer com devoluções voluntárias de R$ 60 e R$ 40. Considerar também o montante comprometido por devoluções em voo. A soma efetivada não pode exceder R$ 80. O pagamento original conserva seu registro de liquidação.

### Ordem e evidência

Usar barreiras, relógio injetável e pontos de interrupção em fixtures. Para convergência, observar condição verificável com prazo, capturando o último estado no vencimento.

## Dos princípios aos 192 verbetes

Os verbetes têm dois índices. A matriz organiza por família e prioridade. O roteiro organiza por capacidade, modalidade e contraexemplo. Assim é possível partir de um incidente ou procurar um padrão pelo nome.

### Fundamentos no caso Pix

| Tema | Mudança ou prova |
|---|---|
| OOP, SRP e encapsulamento | Introduzir devolução parcial sem permitir que uma tela altere o saldo. Separar a apresentação do comprovante da decisão financeira. |
| OCP, LSP, ISP e DIP | Acrescentar um adaptador de participante e rodar o mesmo contrato de aceitação para os dois. Separar consulta e envio. O domínio depende das portas que consome. |
| Builder, Adapter e State | Reutilizar um builder e provar independência. Traduzir um código externo desconhecido sem inventar sucesso. Receber confirmação atrasada e manter a transição válida. |
| Padrões alternativos | Comparar transação simples com Saga à medida que a fronteira passa a outro processo. Aplicar Event Sourcing apenas a uma variante cuja história será reconstruída. |
| Padrões distantes do caminho crítico | Usar Game Loop no relógio do simulador; Spatial Partition num mapa sintético de atendimento; Bytecode num avaliador de políticas fictícias. Declarar o custo e a condição que justificaria cada técnica. |

### Cobertura de estudo

23 GoF, 38 da trilha principal, 46 comparativos e 85 eletivos. O roteiro distribui cada verbete em um dos 11 módulos e traz um contraexemplo aplicável. Sidecar, Inbox, dead-letter e redrive, fencing, idempotência HTTP e evolução de contrato são exercícios complementares.

### Ficha de conclusão

Anotar a hipótese, construir a referência e a variante defeituosa, executar a mesma entrada e guardar o resultado. Para mudança estrutural, comparar o diff e as dependências afetadas. Para desempenho, conservar o mesmo resultado e repetir a medição. A alternativa simples pode vencer.

## Pirâmide e contratos externos

Uma suíte descoberta no Test Explorer cobre o núcleo. Os níveis de cima exercitam as fronteiras em que o defeito é observável. O relatório precisa permitir que outra pessoa explique por que o saldo final está correto.

### Suítes e critérios

| Nível | Prova e ferramentas propostas |
|---|---|
| Unitário e propriedades | xUnit testa dinheiro em BRL, transições e regras de reserva. Gerar sequências de confirmação, rejeição, duplicatas e devoluções e confrontar com um modelo de referência. |
| Componente e arquitetura | Hospedar API em processo, simular portas e verificar contrato HTTP, composição de DI, isolamento entre variantes, direção das referências e descoberta no IDE. |
| Integração real | Com SQL e broker reais, conferir atomicidade de outbox e inbox, barreiras concorrentes, reentrega e recuperação. Redis cobre leitura, TTL e expiração. |
| Contrato externo | Versionar no Bruno as coleções de diretório e liquidação simulados. Cobrir aceitação, repetição com a mesma identidade, consulta, rejeição e campos obrigatórios. Validar provedor e consumidor contra exemplos acordados; versionar envelopes de evento e testá-los com xUnit. |
| E2E | Pela API de entrada, iniciar, perder resposta, acompanhar e conciliar um Pix. Comparar a evidência financeira dos dois lados. Na jornada visual do portal, navegar até o comprovante. |
| Carga e operação | Em perfil dedicado, provocar saturação, queda de processo e falha do sidecar. Registrar p95, profundidade de fila, tempo de recuperação e número de efeitos. |

### Allure como material de estudo

Agrupar por jornada, padrão, variante e nível. Anexar topologia, falha aplicada, valores inicial e final, eventos entregues e efeitos consolidados. Converter o resultado Bruno por requisição para o formato aceito pela versão fixada do relatório; validar contagem e falha de exemplo. Remover dados sensíveis dos anexos.

### Verde com significado

O teste da variante defeituosa descreve e exige o sintoma previsto. A referência tem testes próprios para a propriedade correta. Um defeito inesperado falha a pipeline; o relatório preserva a distinção entre demonstração didática e regressão.

## Marcos e pipeline de tronco

Uma branch curta por mudança vertical. A primeira versão estudável já contém um Pix, um defeito reproduzível e as evidências das duas variantes.

### Marcos com saída verificável

| Marco | Critério de aceite |
|---|---|
| 1 · Substituição | Mapeamento do sample anterior e suíte descoberta no IDE. Aceite local, reserva, consulta e erro de diretório passam no host Pix. |
| 2 · Primeira queda real | Outbox, broker e simulador com estado independente. Perder a resposta após liquidar e convergir exatamente para um débito, com relatório associado ao commit. |
| 3 · Entrada duplicada | Submeter em paralelo a mesma chave e também duas intenções legítimas idênticas em valor. Atribuir a cada caso o número correto de pagamentos. |
| 4 · Evolução do domínio | Contrastar rejeição, confirmação tardia, devolução parcial e devoluções concorrentes. Apresentar GET e coleção Bruno correspondentes. |
| 5 · Evolução operacional | Adicionar CQRS, backlog, bulkhead, reconciliação concorrente e sidecar em perfis reproduzíveis. Relatar custos e garantias por cenário. |
| 6 · Cobertura do catálogo | Usar as 192 linhas como backlog. Cada lição aponta para padrão, contraexemplo, teste e evidência. Só contar as que forem implementadas e executadas. |

### GitHub Actions

PRs curtos sobre main executam restauração, build, unidade, arquitetura, contratos Bruno, integração e a jornada crítica. Um check obrigatório agrega os resultados e bloqueia regressões. No push para main, executar a cobertura completa e publicar Allure associado ao SHA. Agendar variações mais caras de carga, kind e replays extensos.

### Critério de publicação

Mesmo com falha, preservar os dados do teste como artefato. Validar que o job de relatório não transforma falha em sucesso. Fixar versões das ferramentas e imagens, usar dados sintéticos, expor o histórico Allure por execução e documentar como reproduzir a jornada localmente.

## Fontes e fronteiras da simulação

Use o material do Banco Central para a semântica de pagamentos. Consulte a referência de cada padrão antes de comparar alternativas de desenho. Os contratos HTTP descritos no plano são próprios do laboratório.

### Banco Central do Brasil

| Documento | Fonte |
|---|---|
| SPI e finalização | https://www.bcb.gov.br/estabilidadefinanceira/sistemapagamentosinstantaneos |
| Diretório de chaves | https://www.bcb.gov.br/estabilidadefinanceira/dict |
| Devolução por iniciativa do recebedor | https://www.bcb.gov.br/content/estabilidadefinanceira/pix/Guia%20MED.pdf |

### Padrões e ferramentas

| Referência | Fonte |
|---|---|
| Catálogo de padrões | https://java-design-patterns.com/patterns/ |
| Transactional Outbox | https://microservices.io/patterns/data/transactional-outbox.html |
| Sidecar no Kubernetes | https://kubernetes.io/docs/concepts/workloads/pods/sidecar-containers/ |
| Bruno no CI | https://docs.usebruno.com/bru-cli/run/options |
| Allure e xUnit | https://allurereport.org/docs/xunit/ |
| Eventos de workflows | https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows |

### Materiais da edição Pix

[matriz.md](matriz.md) ordena os verbetes por família. [roteiro.md](roteiro.md) liga cada verbete a um exercício e a um contraexemplo. O repositório de destino para implementação é github.com/correriadev/engineering-lab.
