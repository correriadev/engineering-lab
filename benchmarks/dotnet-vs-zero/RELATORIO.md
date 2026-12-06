# Relatório: build .NET e Zero C#

**Data:** 4 de dezembro de 2026  
**Ambiente:** macOS 26.6, ARM64, .NET SDK 10.0.404 e runtime 10.0.15  
**Engineering Lab:** commit [`6ff5d8b`](https://github.com/correriadev/engineering-lab/commit/6ff5d8b40b467231392e729da9d8b09e702640d3)  
**Fork Zero C#:** commit [`27552f8`](https://github.com/correriadev/zero-csharp/commit/27552f8eb38a54e038b660626530ac0fc9a12ffc)

**Atualização:** a investigação posterior encontrou uma adaptação experimental do participante em Native AOT que passou em 14 verificações de rotas. O resultado original abaixo continua válido para o código sem adaptações. Veja [Causa raiz e alternativas](CAUSA-RAIZ.md).

## Conclusão

O Zero C# realmente gerou um programa muito menor no exemplo mínimo testado. Compilando o mesmo `samples/Hello.cs` do fork, o executável Zero teve **50.936 bytes**, contra **1.236.072 bytes** no Native AOT oficial do .NET: **95,88% menor**, ou cerca de **24,3 vezes menor**. Ambos executaram e produziram a mesma mensagem.

Esse resultado não significa que o Engineering Lab inteiro ficará 95,88% menor. O Zero não é um substituto direto para as bibliotecas e o runtime usados pelo laboratório: uma tentativa com o código real do domínio falhou na compilação. Além disso, o participante Pix publicado com Native AOT oficial compilou, mas falhou no primeiro teste HTTP. Minha recomendação é manter o .NET convencional para o laboratório como está e estudar AOT ou Zero em experimentos isolados, com testes funcionais antes de qualquer migração.

## O que significa “mais baixo nível”

Nos três casos o desenvolvedor escreve C#. A diferença está no que vem junto e em quando o código de máquina é gerado:

1. **.NET convencional:** o compilador produz código intermediário, chamado IL. O runtime .NET e o compilador JIT geram instruções nativas durante a execução; o runtime fornece recursos como coleta automática de lixo (GC).
2. **.NET Native AOT:** a publicação compila antecipadamente para código nativo. O programa não precisa do runtime .NET instalado na máquina de destino, mas inclui partes necessárias do runtime, incluindo gerenciamento de memória. Há restrições para recursos dinâmicos. [Documentação Microsoft sobre Native AOT](https://learn.microsoft.com/pt-br/dotnet/core/deploying/native-aot/).
3. **Zero C#:** usa o compilador bflat e uma biblioteca própria, `zerocore`, para gerar código nativo com suporte mínimo, sem o runtime .NET convencional nem GC. O programa ainda contém código de inicialização e bibliotecas de suporte e, neste teste, depende da biblioteca de sistema do macOS. Não é necessário escrever linguagem de máquina. [README do fork testado](https://github.com/correriadev/zero-csharp/blob/27552f8eb38a54e038b660626530ac0fc9a12ffc/README.md).

Portanto, tanto Native AOT quanto Zero já produzem código de máquina. O tamanho menor do Zero vem principalmente da combinação de compilação antecipada, biblioteca reduzida e exclusão de muitos recursos do runtime tradicional, não de uma linguagem C# diferente.

## Comparação do mesmo programa mínimo

Usei o arquivo `samples/Hello.cs` do fork sem modificações, em Release, para macOS ARM64. Todos os executáveis abaixo terminaram com código 0 e imprimiram `Hello from zero-mode!`. Os tamanhos são a soma dos bytes lógicos dos arquivos publicados, sem símbolos de depuração; bibliotecas do próprio macOS não estão incluídas.

| Modo | Tamanho para distribuir | Runtime .NET separado? | O que foi medido |
|---|---:|---|---|
| .NET convencional, dependente de framework | 129.070 bytes (126,0 KiB) | Sim | Quatro arquivos; o runtime compartilhado não está incluído no tamanho. |
| .NET convencional, autocontido | 86.766.573 bytes (82,75 MiB) | Não | 190 arquivos, incluindo o runtime. |
| .NET Native AOT | 1.236.072 bytes (1,18 MiB) | Não | Um executável nativo. |
| Zero C# compilado do fork | 50.936 bytes (49,74 KiB) | Não | Um executável nativo com o suporte mínimo do projeto. |

O número pequeno da primeira linha não é equivalente aos outros: a máquina de destino precisa ter o runtime .NET apropriado instalado. As três últimas alternativas incluem o necessário para iniciar sem essa instalação, embora ainda usem bibliotecas do sistema operacional. A comparação principal pré-definida era Zero contra Native AOT: neste programa, a diferença de tamanho supera a margem de 10% estabelecida no protocolo.

Para compilar o fork diretamente usei seu `zerocore/`, `lib/`, `samples/Hello.cs` e scripts do commit acima, com o bflat do pacote `ZeroCSharp.Bflat.osx-arm64` 0.18.0, compilado do commit `b56c67c5fb98446ae89be79f3b0745608e081976` do fork de bflat. Os arquivos gerados foram ligados com as ferramentas locais do macOS. Em outra rodada independente, o SDK publicado `ZeroCSharp.Sdk` 0.18.0 também gerou um exemplo funcional; o metadado desse pacote aponta para o commit upstream `a6fdd6c25731cc7dc1b6f2f8ca1e5aee0fc440d3`, que não é o mesmo identificador do commit clonado. [Medições e hashes](evidence/fork-measurements.json) · [Compilação do fork](evidence/fork-objects.log) · [Link do fork](evidence/fork-link.log).

## Engineering Lab: build e testes

A pasta inicialmente aberta no ambiente estava vazia, sem commits e sem remoto. Para testar o projeto correto, usei uma cópia temporária do repositório GitHub, sem alterar seus arquivos rastreados.

- `dotnet build engineering-lab.sln -c Release`: **sucesso, 0 erros e 0 avisos**.
- Testes que não exigem a infraestrutura distribuída: **224 aprovados**, sendo 18 de domínio, 8 de fundamentos, 96 de lições de domínio e 102 de operações.
- Não executei as suítes distribuídas ou de navegador que dependem de SQL Server, RabbitMQ, Redis e demais componentes; por isso os 224 testes não provam a jornada Pix completa.

Os logs estão em [evidence/](evidence/); os comandos e o protocolo estão em [REPRODUCE.md](REPRODUCE.md) e [PROTOCOL.md](PROTOCOL.md).

### Participante Pix publicado

O participante é um dos componentes do laboratório, não a aplicação Pix inteira. Para cada versão funcional, iniciei o processo com um banco SQLite temporário, consultei `/health`, enviei duas vezes a mesma instrução de R$ 80 e verifiquei que o extrato continha uma liquidação. Isso testa a idempotência desse componente, não o débito, a reserva ou a reconciliação de ponta a ponta.

| Publicação do participante | Arquivos distribuídos, sem símbolos | Resultado do teste local |
|---|---:|---|
| .NET dependente de framework | 2.140.313 bytes (2,04 MiB), mais runtime externo | `/health` 200; repetição da instrução e extrato corretos. |
| .NET autocontido | 118.872.856 bytes (113,37 MiB) | `/health` 200; repetição da instrução e extrato corretos. |
| .NET Native AOT | 16.074.453 bytes (15,33 MiB) | Publicação concluiu, mas `/health` retornou **HTTP 500**. |

A publicação AOT inclui o executável, a biblioteca nativa SQLite e um arquivo de metadados. Ela **não passou no requisito funcional**, portanto seu tamanho não representa uma alternativa pronta para implantação. O log mostrou `System.NotSupportedException` por falta de metadados JSON para `Pix.Participant.ReceiverRule`; reproduzi o erro com uma segunda publicação feita a partir de uma cópia limpa. [Primeira execução](evidence/participant-check.json) · [Reprodução limpa](evidence/participant-aot-clean-check.json).

Um próximo passo técnico seria investigar a geração de metadados de `System.Text.Json` em tempo de compilação e o registro dos tipos usados pelas rotas; isso é um ponto de partida, não uma correção verificada. APIs ASP.NET Core têm suporte parcial a AOT e precisam de testes após a publicação. [Suporte ASP.NET Core a Native AOT](https://learn.microsoft.com/pt-br/aspnet/core/fundamentals/native-aot?view=aspnetcore-10.0) · [Geração de código para JSON](https://learn.microsoft.com/pt-br/dotnet/standard/serialization/system-text-json/source-generation).

### Compatibilidade do Zero com o domínio real

Tentei compilar o arquivo [`Payments.cs`](https://github.com/correriadev/engineering-lab/blob/6ff5d8b40b467231392e729da9d8b09e702640d3/src/Pix.Domain/Payments.cs) sem alterá-lo com `ZeroCSharp.Sdk` 0.18.0. Com os imports implícitos do projeto, a compilação falhou porque `System.Linq` e `System.Net.Http` não estavam disponíveis. Em uma segunda tentativa diagnóstica, desabilitei os imports automáticos e acrescentei somente `global using System` em um arquivo separado: a compilação continuou falhando em `value.Any(char.IsControl)`, que usa LINQ. [Primeira tentativa](evidence/zero-domain.log) · [Diagnóstico](evidence/zero-domain-diagnostic.log).

Isso é apenas um exemplo concreto da incompatibilidade; não fiz uma tentativa de portar todo o laboratório. Os projetos reais também dependem de ASP.NET Core, SQL Server, Redis e RabbitMQ, e usam `catch` em operações de recuperação. A documentação do Zero informa que apenas parte da biblioteca padrão está disponível e que `throw` não fornece a recuperação usual por `catch`. Substituir essas dependências e preservar o comportamento exigiria trabalho de adaptação significativo. [Limitações do fork](https://github.com/correriadev/zero-csharp/blob/27552f8eb38a54e038b660626530ac0fc9a12ffc/docs/concepts/limits.md).

## Custos e limites

- **Memória:** sem GC, objetos alocados normalmente podem não ser liberados durante a execução; o projeto oferece arenas que o programador precisa administrar. Liberar uma arena cedo demais pode deixar referências inválidas. Isso pesa especialmente em serviços de longa duração.
- **Bibliotecas e erros:** a sintaxe C# não garante compatibilidade com todos os pacotes NuGet, APIs do .NET e padrões de tratamento de exceção. Native AOT também tem restrições, ainda que menos amplas que uma troca de runtime e biblioteca.
- **Licenças:** o repositório informa licença MIT para `zerocore` e SDK, enquanto o compilador bflat usado é AGPL-3.0; o próprio projeto recomenda ler a ressalva de origem do `zerocore`. É necessário revisar os componentes e suas condições antes de uso comercial.
- **Generalização:** o ganho de tamanho foi medido em um exemplo de console mínimo, em uma arquitetura e com uma combinação de opções. Não medi velocidade de compilação, inicialização, consumo de memória ou vazão; não há base para afirmar que uma opção seja mais rápida.
