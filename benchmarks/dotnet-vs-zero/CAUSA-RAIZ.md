# Zero C# no Engineering Lab: causa raiz e alternativas

**Data e versões:** 4 de dezembro de 2026; Engineering Lab `6ff5d8b`; fork Zero `27552f8`; ZeroCSharp.Sdk 0.18.0; .NET SDK 10.0.404; macOS ARM64. Os experimentos usaram cópias temporárias, sem alterar o projeto original.

## Resposta direta

É possível usar Zero em partes do sistema e também é possível construir uma versão mais ampla do participante com Zero. O impedimento é que **o Zero não fornece o mesmo contrato de execução e de bibliotecas que o Engineering Lab pressupõe**. Compilar C# para instruções nativas resolve a tradução do código; não cria automaticamente as APIs, o coletor de lixo, o tratamento de exceções, o ASP.NET Core e os clientes de banco e mensageria esperados por esse código.

A barreira não é absoluta. Nesta investigação:

1. Um adaptador LINQ pequeno permitiu compilar o arquivo original do domínio no Zero, mas um valor inválido encerrou o processo em vez de ser capturado como no .NET.
2. Uma biblioteca nativa Zero foi chamada de um programa .NET e reproduziu a regra real de valor positivo nos seis valores testados.
3. Um programa Zero chamou o SQLite por sua API C e registrou uma única linha para duas inserções idênticas. É uma prova de acesso ao banco, não uma implementação do participante Pix.
4. Uma cópia adaptada do participante passou em 14 verificações de rotas com Native AOT oficial; o código sem adaptação falhava com HTTP 500.

Os dois primeiros resultados mostram caminhos para Zero. O terceiro mostra que a falha anterior de AOT tinha uma causa corrigível para as rotas testadas. Nenhum deles comprova uma migração completa do laboratório.

## Onde está a incompatibilidade

### 1. O pacote .NET tem um contrato além da sintaxe C#

O participante usa `Microsoft.Data.Sqlite` 10.0.11. Ao adicioná-lo a um projeto Zero, o NuGet recusou a restauração: **`NU1202`, pacote `netstandard2.0` incompatível com `zero03`**. [Log](investigation/evidence/sqlite-package.log).

Para verificar se o problema era apenas a etiqueta do pacote, referenciei diretamente a DLL `Microsoft.Data.Sqlite` já restaurada, sem selecionar o pacote pelo NuGet. A compilação avançou, mas falhou com **`CS0012`: falta `System.Data.Common`, que define `DbConnection`**. [Log](investigation/evidence/sqlite-direct-reference.log).

O próprio código de [`SqliteConnection`](https://github.com/dotnet/efcore/blob/main/src/Microsoft.Data.Sqlite.Core/SqliteConnection.cs) herda de `DbConnection` e usa várias bibliotecas .NET e a camada `SQLitePCL`. Ou seja, alterar o alvo ou recompilar apenas essa DLL não fornece suas dependências nem garante a mesma semântica. O arquivo do domínio Pix também usa LINQ; ao remover os imports implícitos, `value.Any(char.IsControl)` continuou sem compilar no Zero.

**É possível portar a partir do código-fonte?** Sim, em princípio. Seria necessário adaptar o projeto e todas as dependências realmente usadas: fornecer ou substituir os tipos esperados de `System.Data.Common` e outras APIs, ajustar chamadas nativas, erros, ciclos de vida e concorrência, e rodar testes de compatibilidade. Também é possível criar uma implementação menor com a mesma interface que o Pix efetivamente usa. O teste acima não demonstra que esse trabalho seja impossível; demonstra que não é uma simples recompilação do pacote existente.

Para testar uma adaptação pontual, forneci um pequeno método `Any` para `string` e imports explícitos, mantendo `Payments.cs` sem alterações. O programa Zero compilou, com um aviso de nulabilidade. Executei o mesmo programa de teste separado nas duas opções:

| Entrada para `PaymentRequest.Validate()` | .NET | Zero com adaptador |
|---|---|---|
| Valor válido: 8.000 centavos | Aceitou, saída 0 | Aceitou, saída 0 |
| Valor inválido: 0 centavos, protegido por `try/catch` | Capturou `invalid_amount`, saída 0 | Exibiu `Unhandled exception: invalid_amount` e terminou por `SIGABRT` |

O caso inválido foi executado em um subprocesso isolado com geração de core dump desabilitada. É uma demonstração de dois casos, não uma avaliação completa do domínio. Ela mostra que resolver uma ausência de API pode fazer o código compilar e, ainda assim, preservar um comportamento diferente. [Adaptador](investigation/domain-shim/zero/LinqShim.cs) · [Saídas](investigation/evidence/domain-shim-comparison.json).

### 2. Memória e erros têm semânticas diferentes

No .NET, o coletor de lixo gerencia objetos comuns; no Zero, alocações comuns fora de uma arena normalmente permanecem vivas. Um serviço que processa pedidos continuamente precisa delimitar e liberar memória por operação, sem manter referências para áreas já liberadas.

No tratamento de erros, o impacto é concreto. O worker Pix captura `JsonException` e envia envelopes inválidos para a fila de mensagens rejeitadas. No Zero, um `throw` não executa um `catch` C# normal como no .NET; `Catch.Run` é uma alternativa específica do projeto, mas não faz o mesmo desenrolamento de `finally` e `using`. Isso pode mudar a liberação de conexões, transações e locks. Seria necessário redesenhar esse fluxo, não apenas trocar a sintaxe. [Recuperação de erros no fork](https://github.com/correriadev/zero-csharp/blob/27552f8eb38a54e038b660626530ac0fc9a12ffc/docs/how-to/recover-from-errors.md) · [Código do worker](https://github.com/correriadev/engineering-lab/blob/6ff5d8b40b467231392e729da9d8b09e702640d3/src/Pix.Worker/SettlementConsumer.cs).

O Zero já oferece alguns recursos semelhantes aos do .NET, inclusive sockets, JSON e `async` baseado em fibras. Isso não significa que `Task`, bibliotecas e agendamento tenham compatibilidade integral com aplicações escritas para o runtime completo. A documentação do fork também informa que essa versão não fornece `HttpClient` nem servidor HTTP e que o TLS disponível é do lado cliente, com limitações. [Rede](https://github.com/correriadev/zero-csharp/blob/27552f8eb38a54e038b660626530ac0fc9a12ffc/docs/how-to/use-the-network.md) · [TLS](https://github.com/correriadev/zero-csharp/blob/27552f8eb38a54e038b660626530ac0fc9a12ffc/docs/how-to/use-https.md).

### 3. O aplicativo depende de mais do que o domínio

O PSP usa ASP.NET Core, autenticação JWT, `Microsoft.Data.SqlClient` e `StackExchange.Redis`; o worker usa ASP.NET Core e `RabbitMQ.Client`; o participante usa ASP.NET Core e SQLite. Só as dependências resolvidas do PSP somaram 25 pacotes NuGet mais o projeto de domínio na restauração examinada. Esses números não medem dificuldade, mas mostram que portar apenas `Payments.cs` não porta o aplicativo.

## Alternativas demonstradas

### A. .NET como aplicação e Zero como biblioteca nativa

Criei uma biblioteca Zero com a função C `pix_require_positive(long) -> int`. Um processo .NET carregou essa biblioteca e comparou suas respostas com `PixRules.RequirePositive` do domínio original:

| Entradas | Resultado |
|---|---|
| `long.MinValue`, `-1`, `0`, `1`, `8000`, `long.MaxValue` | **6 de 6** resultados iguais ao domínio .NET |

O processo .NET traduziu o código numérico de erro para o mesmo significado da exceção original. [Fonte da biblioteca](investigation/native/Amount.cs) · [Comparador](investigation/host/Program.cs) · [Saída](investigation/evidence/native-bridge.log).

Isso prova a comunicação para uma regra pequena, não um benefício de velocidade nem uma implementação das demais regras. A biblioteca nativa teve 50.432 bytes, **mas o processo hospedeiro ainda precisa do .NET**: adicionar essa biblioteca não torna a aplicação inteira pequena. Na fronteira devem passar tipos compatíveis com C e responsabilidades de memória explícitas. Um `abort` dentro da biblioteca pode encerrar também o processo .NET. [Bibliotecas nativas no fork](https://github.com/correriadev/zero-csharp/blob/27552f8eb38a54e038b660626530ac0fc9a12ffc/docs/how-to/build-a-native-library.md).

É uma opção para lógica isolada que tenha motivo para existir em Zero, compartilhada com outro programa nativo ou executada em uma plataforma restrita. Para uma única comparação `cents > 0`, a complexidade adicional não se justifica por si só.

### B. Participante reescrito em Zero, reaproveitando SQLite C

Compilei um programa Zero que acessou `libsqlite3` diretamente, criou um banco **em memória**, executou duas inserções da mesma chave e conferiu:

```text
rows=1 total=8000
```

[Fonte](investigation/sqlite-native/Program.cs) · [Build](investigation/evidence/sqlite-native-build.log) · [Resultado](investigation/evidence/sqlite-native-run.log) · [Bibliotecas dinâmicas](investigation/evidence/sqlite-native-libraries.log). O executável mediu 51.024 bytes, mas usa o SQLite do macOS; esse número não inclui a biblioteca nem representa o tamanho de um participante completo.

Para chegar ao participante real, seria preciso:

1. Substituir `Microsoft.Data.Sqlite` por uma camada com comandos parametrizados, transações, tratamento de erros, fechamento e concorrência, preservando o banco e as regras do `ParticipantStore`.
2. Implementar ou integrar HTTP, roteamento, JSON e os contratos novos e legados; substituir o que hoje é fornecido pelo ASP.NET Core.
3. Preservar idempotência, conflito de identidade, regras de rejeição, perda de resposta depois do commit e todos os detalhes de recuperação.
4. Comparar as duas implementações com os mesmos testes e dados, incluindo concorrência, reinício, falha entre commit e resposta e consultas ao extrato independente.

A prova usou `INSERT OR IGNORE` apenas para demonstrar acesso e unicidade. **Ela não detecta uma repetição da mesma chave com conteúdo diferente como conflito**, não testa transações concorrentes e não deve ser usada como implementação Pix. O participante original diferencia essa situação e devolve HTTP 409. [Comportamento de `OR IGNORE` no SQLite](https://www.sqlite.org/lang_conflict.html).

### C. Native AOT oficial com ajustes de JSON

O HTTP 500 observado anteriormente vinha da ausência de metadados de serialização AOT. Na primeira requisição, o ASP.NET inicializou os endpoints e precisou dos metadados de `ReceiverRule`, que não estavam registrados. Em uma cópia temporária, criei um `JsonSerializerContext`, registrei os tipos necessários e substituí respostas anônimas por tipos nomeados equivalentes. [Alteração experimental](investigation/evidence/participant-aot-probe.patch).

Após publicar novamente, comparei com o participante .NET convencional **14 casos**, com os mesmos códigos HTTP e corpos JSON: saúde, regra inválida, liquidação, repetição, conflito, rejeição, extratos e contratos legados, diretório e consulta de rastros. [Resultados](investigation/evidence/participant-aot-routes.json).

| Publicação do participante | Tamanho de distribuição medido | Situação |
|---|---:|---|
| .NET convencional autocontido, original | 118.872.856 bytes — 113,37 MiB | Passou na jornada básica. |
| Native AOT, cópia com adaptações | 16.306.565 bytes — 15,55 MiB | Passou nos 14 casos listados. |

Neste teste a cópia AOT ficou **86,28% menor**. As duas versões usam código diferente, pois a AOT recebeu as adaptações de JSON; os tamanhos não incluem as bibliotecas do macOS. O teste não cobre todas as rotas, falhas, segurança ou a integração completa. A Microsoft documenta o uso de `JsonSerializerContext` para tipos JSON em APIs mínimas com AOT. [Documentação Microsoft](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/native-aot?view=aspnetcore-10.0).

Publiquei também o **PSP original** em AOT: o build concluiu, mas emitiu avisos sobre serialização JSON e sobre análise de compatibilidade de `Microsoft.Data.SqlClient`. Não iniciei esse binário com SQL Server nem executei a jornada distribuída; não é possível concluir que funcione. [Log do PSP](investigation/evidence/psp-aot-build.log).

## Um caminho mais ambicioso: PSP e worker em Zero

Uma implementação Zero de todo o laboratório poderia manter os contratos HTTP, eventos e esquema de dados, mas precisaria substituir ou portar cada fronteira. Existem candidatos nativos para investigar; **nenhum foi testado aqui**, exceto SQLite:

| Necessidade | Caminho possível | Trabalho que continuaria necessário |
|---|---|---|
| HTTP do participante e PSP | Servidor C incorporável, por exemplo [CivetWeb](https://github.com/civetweb/civetweb), chamado por interop | Rotas, autenticação, JSON, cancelamento e contratos equivalentes. |
| SQL Server | [Driver ODBC nativo da Microsoft](https://learn.microsoft.com/sql/connect/odbc/) e driver manager, acessados por interop | Adaptar comandos, parâmetros, transações, tempos-limite, autenticação e distribuição dos drivers. |
| Redis | Cliente C como [hiredis](https://github.com/redis/hiredis) | Adaptar conexões, serialização, expiração, falhas e recursos TLS necessários. |
| RabbitMQ | Cliente C como [rabbitmq-c](https://github.com/alanxz/rabbitmq-c) | Preservar ACK/NACK, reentrega, reconexão, erros e limites de concorrência. |
| Domínio | Portar o C# selecionado e trocar erros por resultados explícitos nas fronteiras | Preservar validações, identidades, transações e comportamento observado. |

Essas bibliotecas não são substitutos verificados das bibliotecas .NET do projeto. A distribuição completa incluiria os clientes, drivers e outras dependências necessários: o tamanho do “olá, mundo” não prediz o tamanho final. Outra rota seria construir uma camada de compatibilidade maior para recompilar bibliotecas .NET; quanto mais semântica de CLR, GC, exceções e reflexão ela reproduzir, maior será a superfície a implementar e manter. Incluir um runtime .NET completo também preservaria muitas bibliotecas, mas reduziria a vantagem de tamanho buscada.

## Recomendação e próximos passos

1. **Se a meta é reduzir o participante existente:** transformar a prova Native AOT em uma alteração revisável no projeto, cobrindo todos os tipos JSON e executando testes completos. Depois investigar os avisos do PSP e do worker em um ambiente isolado com a infraestrutura real.
2. **Se a meta é aprender e explorar Zero:** fazer um segundo participante isolado, começando pela API e SQLite, e usar os mesmos testes do participante atual como contrato. Só comparar tamanhos quando ambos passarem nos mesmos cenários relevantes.
3. **Se apenas um algoritmo ou regra precisar rodar em ambientes nativos:** usar uma biblioteca Zero por interop, com API pequena e limites claros de memória e erros.

O [protocolo](INVESTIGATION-PROTOCOL.md), os [códigos e evidências](investigation/) e as [instruções de reprodução](investigation/README.md) acompanham esta investigação. Nenhum dos experimentos foi integrado ao Engineering Lab original.
