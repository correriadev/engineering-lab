# Estudar CI e entrega contínua com o Pix

A unidade de entrega é o conjunto PSP, worker e participante simulado. O GitHub Actions distingue três evidências: o resultado das suítes em um PR, a procedência de uma imagem publicada e o resultado financeiro observado depois de promover essas imagens. Cada uma responde a uma pergunta diferente.

| Exercício | Como observar |
|---|---|
| Feedback rápido | No PR, acompanhe os projetos xUnit independentes de serviços enquanto os outros runners preparam SQL Server, Redis e RabbitMQ. Compare os tempos por suíte no resumo. |
| Diagnóstico | Em um PR de estudo, altere uma expectativa de saldo para provocar uma regressão. Confira o primeiro teste que falhou, o check agregado e os anexos. Reverta o defeito antes do merge. |
| Mudança de versão | O ensaio em `scripts/upgrade/` parte de uma revisão anterior do próprio Pix. O worker cai após a liquidação externa e antes do ACK. A candidata precisa recuperar a operação. Outro pagamento começa na candidata e termina na versão anterior com o banco já migrado. |
| Recuperação sob carga | O CI inclui o exercício curto no Allure consolidado. O workflow operacional também o executa isoladamente e publica seu próprio Allure; agendamento e execução manual usam carga prolongada. |
| Promoção imutável | Depois de CI aprovada para um push na main, o release publica as três imagens no GHCR e verifica a procedência de cada digest. O staging efêmero executa novamente as suítes .NET, o Bruno, a reentrega do broker e a recuperação de processo contra essas imagens exatas antes da promoção. Consulte o manifesto, os resultados sanitizados e a evidência de promoção no artefato da execução. |
| Proteção de main | O ruleset versionado exige PR, o gate geral e o contrato da release. A efetivação é administrativa em Settings → Rules → Rulesets. Para trabalho individual, a política permite zero aprovações humanas. |

## Medir o efeito de uma mudança

Execute `python scripts/metrics/pr_latency.py --limit 30` para consultar execuções de PR pela API do GitHub. O tempo começa na criação da execução, inclui a fila e termina no último job executado. A primeira falha usa o término do primeiro step que registrou falha. Cancelamentos e reexecuções são excluídos e contados à parte. A ferramenta usa percentil por posto e retorna nulo quando faltam observações. Para um repositório privado, forneça um token somente de leitura por GH_TOKEN.

Antes desta divisão em jobs, as quatro primeiras execuções concluídas do PR produziram mediana de 185 s e p95 de 258 s de duração. Duas falharam, com primeiro diagnóstico aos 65 s e 163 s. Essa amostra pequena serve para reproduzir a medição. Ao comparar períodos, registre também minutos totais de runner: o paralelismo pode antecipar feedback aumentando o custo.

## Ler uma falha de entrega

O ensaio de atualização e rollback e o exercício operacional registram seus resultados reais no Allure, com JSON anexo quando existe evidência. Falha do processo ou ausência do JSON não se torna resultado verde. O PR também valida o fluxo de release com digests de um registro local descartável.

CI vermelha impede a entrega do commit. Falha de atestação ou divergência do digest deve encerrar a promoção antes de iniciar o staging. Uma imagem candidata pode existir no registro mesmo quando a promoção falha. O manifesto promovido identifica as três imagens aceitas juntas. No rollback, volte a apontar para digests conhecidos e confirme a compatibilidade dos eventos pendentes e do schema. O ensaio v1/v2 usa infraestrutura e migração didáticas próprias.
