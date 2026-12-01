# Exercícios Pix de operação e apresentação

Os módulos 06 a 11 contêm 101 lições. Cada método xUnit tem o nome oficial do verbete em um trait `Pattern`. A variante de referência está no componente C# ou na biblioteca padrão; o método reproduz o contraste na mesma fixture. Os testes podem ser selecionados no Test Explorer por classe ou trait. O projeto é `tests/Pix.Lessons.Operations.Tests/Pix.Lessons.Operations.Tests.csproj`.

| Módulo | Exercícios | O que observar |
|---|---:|---|
| 06 | 19 | Ordem dos comandos, quantidade de admissões, perda de estado após reconstruir o ator, cancelamento e recursos por thread. |
| 07 | 10 | Chamadas ao participante em falha, capacidade protegida, momento em que um produtor pode continuar e trabalho pendente após reabrir o spool. |
| 08 | 15 | Total em centavos, composição dos lotes, duplicação entre partições e coerência da imagem publicada para leitura. |
| 09 | 12 | Orçamento de tentativas, rejeição de token obsoleto, expiração de estado e continuidade de identidade e rastreamento entre componentes. |
| 10 | 22 | Limites das dependências, isolamento das fixtures, contratos dos adaptadores, mutações fora do dono do estado e recursos liberados em falha. |
| 11 | 23 | Estado de pagamento mostrado ao pagador, intenções em voo, mascaramento, ordenação de respostas e comandos que a apresentação pode disparar. |

## Como ler o índice

`catalog.json` é um array de objetos.

| Campo | Significado |
|---|---|
| `pattern` | Nome do verbete no roteiro. Coincide com o trait xUnit. |
| `module` | Número inteiro do módulo. |
| `testClass`, `testMethod` | Classe totalmente qualificada e método xUnit. As linhas de uma teoria apontam para o mesmo método. |
| `implementation`, `testFile` | Caminhos a partir da raiz do repositório. A variante defeituosa está próxima às asserções no arquivo de teste. |
| `source`, `capability`, `modality`, `scenario`, `counterexample` | Endereço do verbete, título do módulo e proposta original de estudo. Os limites abaixo qualificam a parte efetivamente exercitada. |
| `test` | Identificador completo classe.método para integração com o relatório. |
| `scope`, `limits` | Fronteira realmente exercitada e limite de interpretação da lição. |

O participante em rede, o broker, o banco e o portal pelo navegador precisam de suas próprias suítes para comprovar propriedades da implantação. Aqui a reprodutibilidade vem de tarefas suspensas por sinais, fontes de tempo controladas e atores e buffers pequenos. O journal e o spool usam diretórios temporários reais. Os experimentos de custo mantêm um resultado de referência conhecido. Uma comprovação de throughput, p95 ou ganho de alocações exige um ensaio de carga específico.

Por exemplo, em **MapReduce** há dois Pix de R$ 80 com identidades diferentes, uma devolução de R$ 20 e uma reentrega do primeiro Pix. O gabarito é R$ 140. A redução que agrupa pela identidade antes de deduplicar devolve esse total. O contraexemplo deduplica em cada bloco de entrada e contabiliza R$ 220 quando as duas entregas ficam em blocos distintos.
