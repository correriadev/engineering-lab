# Das duas bases ao sample Pix

O engineering-lab concentra aplicação, infraestrutura, material de estudo e suítes. O host Pix ocupa o lugar de ReferenceApi neste repositório. A tabela relaciona capacidades das bases de origem com entradas concretas no novo sample.

| Origem | Aplicação Pix e forma de verificar |
|---|---|
| Fundamentos · OOP (classe e objeto, estado, encapsulamento, abstração, herança, composição e polimorfismo) | Instâncias independentes de saldo, reserva por comportamento, políticas injetadas e exportação de comprovantes. [Código](../lessons/Pix.Fundamentals/Reservations.cs) e [suíte](../tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |
| Fundamentos · SOLID | Separar regras de reserva, apresentação e persistência. Substituir a porta de liquidação ou sua implementação e rodar o contrato compartilhado. A suíte de arquitetura verifica as dependências do núcleo. [Regras](../src/Pix.Domain/Payments.cs), [contratos de participante](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs) e [fundamentos](../tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |
| Fundamentos · DemoDI | Injetar várias políticas, resolver genéricos abertos, comparar transient/scoped/singleton e detectar dependência cativa. [Suíte de DI](../tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |
| Fundamentos · ProjetoA e ProjetoB | Compilar um consumidor externo de um exportador ou reserva. Provar acesso permitido e diagnósticos do compilador para alteração privada, herança de classe selada e membros de outra assembly. [Provas de compilação](../tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |
| Fundamentos · DesignPatterns | Os 23 GoF incluem cenários como Builder com estado compartilhado, Strategy de política e Adapter de status. A matriz identifica a prioridade GoF. [Matriz](matriz.md) |
| Boilerplate · API, SQL e cache | Criar Pix e observar o razão de forma independente. Na primeira leitura de comprovante, exigir cache ausente, preencher o Redis, conferir valor e TTL até 300 s. [Suíte do sample](../tests/Pix.Sample.Tests/SampleJourneys.cs) |
| Boilerplate · catálogo HTTP simulado | Diretorio de chaves determinístico. Verificar código 502 do PSP, chamada correlacionada, ausência de pagamento e de reserva quando a consulta externa falha. [Suite e journal](../tests/Pix.Sample.Tests/SampleJourneys.cs) |
| Boilerplate · teste descoberto, evidência e execução | xUnit, suíte Playwright, testes reais SQL/RabbitMQ, contratos Bruno e Allure 3. A pipeline executa as mesmas suítes, preserva resultados e separa execução por commit. [CI](../.github/workflows/pix-lab.yml) |
| Laboratório distribuído | Outbox, Inbox, replay, conciliação, devoluções, recuperação de dead-letter e sidecar. Cruzar a prova de componente com o experimento operacional correspondente. [Worker](../src/Pix.Worker/README.md) e [execução](../infra/README.md) |

As regras públicas do Pix servem de referência de domínio. As rotas da API, as falhas programáveis e a escrituração usada nas fixtures pertencem ao simulador do laboratório. [SPI](https://www.bcb.gov.br/estabilidadefinanceira/sistemapagamentosinstantaneos) · [DICT](https://www.bcb.gov.br/estabilidadefinanceira/dict)
