# Exercício operacional do Pix

O workflow executa o perfil `prolonged` em agendamento e por `workflow_dispatch`: o worker fica parado por pelo menos 120 segundos enquanto 120 pagamentos sintéticos são enviados a aproximadamente um por segundo. No PR que altera este workflow ou os arquivos nesta pasta, o perfil `smoke` usa 12 segundos e 12 pagamentos para validar o próprio exercício antes do merge. O PR usa apenas token de leitura e nenhuma credencial de ambiente ou segredo.

A execução usa um projeto Compose, portas, senhas, contas e volumes exclusivos e descartáveis. O worker interrompido inclui o relay e o consumidor; a indisponibilidade medida é **do worker inteiro**, não da contraparte ou do broker. A idade e o backlog referem-se a eventos ainda não publicados na Outbox. O tempo de recuperação é medido a partir da tentativa de iniciar o worker até a Outbox esvaziar e todos os pagamentos terem sido liquidados, limitado a 180 segundos. A taxa de aceitação e o p95 são medidos no cliente HTTP durante a indisponibilidade; a taxa de liquidação é a quantidade dividida pelo tempo de recuperação. Não são metas de produção nem benchmark de capacidade.

O artefato `evidence.json` contém as amostras, contagens, tempos e uma linha de conciliação para cada pagamento, incluindo débito e saldo no PSP e efeito no extrato independente. As identidades são sintéticas e exclusivas da execução. Erros são registrados pelo tipo, sem logs ou corpos de resposta. Se o exercício falhar antes de criar o arquivo de evidência, o workflow poderá não gerar artefato.

Para ensaiar localmente, com Docker Compose recente e acesso às imagens necessárias:

```bash
OPS_PROFILE=smoke scripts/operations/run.sh
```

Sem `OPS_PROFILE`, é executado o perfil prolongado. O encerramento normal, erro ou interrupção aciona a remoção dos containers, volumes e imagens específicas do projeto. O arquivo de evidência fica em `artifacts/operations/evidence.json`.
