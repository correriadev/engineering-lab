# Ensaio de atualização e reversão

Execute `bash scripts/upgrade/smoke.sh` na raiz, com Docker, Docker Compose, Git e Python 3. O commit publicado `b8c09a1bd25ea2476658002e7f5e58f6c52542b0` deve estar no clone; `PIX_UPGRADE_BASE_REF` pode selecionar outro commit compatível. O ensaio usa um projeto Compose, portas e volumes descartáveis próprios e remove-os ao terminar. As imagens de baseline vêm de `git archive`; por padrão as imagens candidatas são compiladas do checkout, inclusive alterações ainda não commitadas.

Para ensaiar imagens candidatas já publicadas, forneça as três variáveis `PIX_PSP_IMAGE`, `PIX_WORKER_IMAGE` e `PIX_PARTICIPANT_IMAGE`, todas com referência imutável terminada em `@sha256:<digest>`. Nesse caso a candidata não é recompilada. O runner precisa ter acesso às imagens. A linha de base continua sendo compilada a partir do commit informado.

O PSP antigo cria um Pix de R$ 80 com o worker parado. O worker antigo publica o envelope v1 e é morto depois da liquidação externa, mas antes de confirmar a entrega ao broker ou gravar o débito local. A migração demonstrativa `002_additive.sql` adiciona uma coluna anulável e é aplicada duas vezes. O candidato deve receber a mesma mensagem reentregue e fechar o pagamento.

Em seguida, o worker candidato é parado e o PSP candidato cria outro Pix, preservando a reserva e o evento ainda não publicado. As imagens anteriores voltam a operar sobre o mesmo banco migrado; o PSP anterior deve reconhecer a solicitação idempotente e o worker anterior deve publicar e concluir esse Pix pendente, mantendo a mesma identidade de evento. Por fim, a versão anterior cria e liquida um terceiro Pix após a reversão. O ensaio compara o razão SQL e o extrato SQLite independente em ambos os lados da reversão.

A migração é **exclusiva deste experimento**: não é executada automaticamente pela aplicação e não altera a versão do schema anunciada para releases normais. Ela demonstra a compatibilidade da alteração específica testada, não garante compatibilidade de futuras migrações, de outros contratos nem de rollbacks que requeiram remoção de dados.

Somente após todas as verificações, o ensaio grava `artifacts/upgrade/evidence.json` com identificadores sintéticos, estados observados e referências das imagens. Um erro encerra o processo com código diferente de zero; a ausência do arquivo indica que não há evidência de sucesso desta execução.
