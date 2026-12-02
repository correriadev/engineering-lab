# Engineering Lab · Pix

Laboratório .NET de arquitetura e testes. Uma conta com R$ 100 envia R$ 80 por Pix. O participante simulado liquida a operação, mas a resposta se perde. O cliente repete a solicitação. Como demonstrar quantas vezes o dinheiro saiu?

O PSP registra a intenção e a reserva no SQL Server. Um worker publica a Outbox no RabbitMQ e entrega a instrução com uma identidade estável. A contraparte registra a liquidação em um SQLite próprio. A suíte consulta as duas fontes após a recuperação e exige **um débito de R$ 80, uma liquidação, R$ 20 disponíveis e nenhuma reserva**. A API, os identificadores sintéticos e o diretório HTTP deste projeto foram desenhados para estudo.

## Por onde começar

1. Abra [engineering-lab.sln](engineering-lab.sln) em um IDE com .NET 10. No Test Explorer, rode os projetos de fundamentos e lições. Filtre pelo nome do método do [índice executável](docs/catalogo.md).
2. Suba o perfil local para as suítes que exercitam SQL Server, Redis, RabbitMQ e o participante externo. O mesmo guia inclui os passos de instalação do Chromium e geração do relatório. [Ambiente e execução](infra/README.md)
3. Abra o [portal do PSP](http://localhost:5100) para iniciar um pagamento ou consultar um comprovante. A suíte [PixJourneys](tests/Pix.E2E.Tests/PixJourneys.cs) reproduz a perda de resposta e outras falhas com contas sintéticas isoladas.
4. Abra a coleção no Bruno e selecione o ambiente **Local** para explorar o contrato em funcionamento. [Coleção e exemplos de eventos](contracts/README.md)
5. No GitHub Actions, abra a execução do PR e baixe o artefato `pix-report-…`. Extraia-o e abra a pasta `allure-report` usando um servidor HTTP local. O relatório conserva o resultado de cada teste e a evidência financeira disponível. [Pipeline](.github/workflows/pix-lab.yml)

O [plano de estudo](docs/plano.md) relaciona os marcos aos critérios de aceite.

### Visual Studio no Windows

Com .NET 10 e Docker Desktop em modo Linux, copie `.env.example` para `.env` e defina as duas senhas locais. Para SQL Server, use uma senha forte compatível com a política da imagem. Inicie a infraestrutura com `docker compose up -d --build`. Copie `pix.runsettings.example` para `pix.local.runsettings` e preencha os mesmos valores. Em **Test → Configure Run Settings → Select Solution Wide runsettings File**, selecione a cópia local. No **Test Explorer**, execute a suíte ou um método individual. Para a jornada de navegador, use o instalador do Chromium indicado no guia da infraestrutura após compilar em Release. [Configuração de exemplo](pix.runsettings.example)

## O que estudar

| Pergunta | Entrada |
|---|---|
| Como navegar pelos 192 padrões e seus contraexemplos? | [Índice por nome com código e teste](docs/catalogo.md), [roteiro em 11 módulos](docs/roteiro.md) e [matriz por família](docs/matriz.md) |
| Como os exercícios antigos de OOP, SOLID, DI e modificadores de acesso aparecem no Pix? | [Migração dos dois repositórios](docs/migracao.md) |
| Por que reentregar uma mensagem pode ser correto? | [Relay e consumidor](src/Pix.Worker), [transações do PSP](src/Pix.Psp/Sql) e [testes distribuídos](tests/Pix.Integration.Tests) |
| Como diferenciar uma operação liquidada de uma solicitação ainda sem resposta? | [Testes de conciliação](tests/Pix.E2E.Tests), [simulador independente](src/Pix.Participant) e [perfil de execução](infra/README.md) |
| O que o cache realmente preserva? | [Teste de comprovante consultando HTTP, SQL e Redis](tests/Pix.Sample.Tests/SampleJourneys.cs) |
| O que acontece quando o sidecar reinicia? | [Experimento em Kubernetes local](infra/kind) |
| Como uma classe fica visível entre assemblies e o que o compilador rejeita? | [Consumidores compilados em teste e ciclos de vida de DI](tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |

## Caminho de uma transferência

```mermaid
flowchart TD
  A["API do PSP"] -->|"reserva, pagamento e outbox"| D["SQL Server do PSP"]
  D -->|"relay"| Q["RabbitMQ"]
  Q --> W["Worker e conciliador"]
  W -->|"envio ou consulta por endToEndId"| P["Participante simulado"]
  P --> E["Extrato externo em SQLite"]
  W -->|"resultado e lançamento"| D
  A -->|"comprovante liquidado"| C["Redis com TTL"]
```

## Fronteiras

O laboratório mantém três identidades com funções distintas. A chave de idempotência identifica uma intenção do cliente dentro da operação. O `endToEndId` identifica a instrução financeira na contraparte. O `eventId` identifica uma mensagem. O identificador de trace serve para observação. Na devolução, uma nova instrução referencia a liquidação original. Os canais HTTP e as contas são fictícios e usam dados sintéticos.

A API do PSP e o worker dividem o armazenamento das transações locais. A contraparte mantém seu próprio extrato. Redis guarda o comprovante de uma liquidação finalizada, com TTL de cinco minutos. O diretório simulado resolve uma chave quando esse modo de iniciação é escolhido. A consulta do saldo usa o modelo de escrita; o extrato projetado pode estar atrasado.

As lições de classe e componente podem reproduzir intencionalmente um defeito. O teste exige a diferença observada entre as implementações. Provas que dependem de reentrega real, persistência entre reinícios ou ciclo de vida de Pod têm suítes e infraestrutura próprias.

A arquitetura da pipeline e seus exercícios estão no [guia de CI e entrega contínua](docs/esteira.md).
