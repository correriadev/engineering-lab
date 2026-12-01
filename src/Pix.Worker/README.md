# Entrega, conciliação e redrive

O PSP grava a reserva e a outbox na mesma transação SQL. O relay publica um envelope persistente numa fila durável, aguarda confirmação do broker e então marca a linha da outbox. Uma queda entre esses últimos passos pode gerar duas publicações. O consumidor verifica o vínculo entre eventId e paymentId na outbox e confirma o recebimento somente após o commit local. A unicidade do lançamento por pagamento e o registro da Inbox protegem o efeito financeiro local.

O participante mantém o próprio extrato SQLite e exige identidade externa estável. Quando a resposta se perde, a reserva fica em conciliação. O worker consulta o participante pelo mesmo endToEndId. Um 404 permite repetir o PUT com a mesma identidade. Resposta temporariamente indisponível, campos divergentes ou conteúdo inconclusivo mantêm a operação pendente. São pressupostos do simulador a deduplicação durável desse identificador e a consulta ao resultado persistido. A entrega admite duplicatas. Uma indisponibilidade externa duradoura também pode prolongar a pendência.

### Orçamento de consultas

Cada rodada faz um GET. Somente um 404 permite um PUT adicional, com a mesma identidade. As duas chamadas compartilham um prazo de cinco segundos. O conciliador disputa no SQL uma janela por pagamento com intervalos de 1, 2, 4, 8, 16 e depois 30 segundos. O próximo horário persiste após a queda do processo. Registros pendentes permanecem disponíveis para conciliação tardia. O limite de frequência é por pagamento; dimensione o orçamento agregado separadamente ao comparar cargas.

## Provas de queda de processo

Após as suítes que compartilham o Compose, `scripts/ci/test_process_recovery.py` para o worker e inicia um Pix. Ele verifica a reserva e a linha de outbox ainda sem publicação e então reinicia o processo. No segundo caso, o teste isola uma instância com `Worker__PauseAfterParticipantFor`, aguarda a confirmação do participante e interrompe a instância com SIGKILL. O worker regular recupera a entrega do broker. O teste compara o eventId, o lançamento do razão e a liquidação no extrato do participante. O escopo de durabilidade do ensaio é o reinício dos processos com os volumes da stack preservados.

## Redrive

O consumidor envia envelopes malformados, incompatíveis ou com associação de identidade inválida para `pix.liquidacoes.dlq`. O relay origina o identificador AMQP MessageId a partir de eventId. Após diagnosticar a mensagem e restabelecer a condição de consumo, republique o evento do laboratório com sua identidade original.

```sh
docker compose run --rm worker --redrive <eventId>
```

O comando recupera o paymentId diretamente da outbox e recompõe o envelope suportado. Só remove a cópia da DLQ após confirmação da nova publicação. Uma queda nesta janela pode produzir outra entrega. Outras mensagens retornam à fila quando a conexão fecha. O processo registra `PIX_LAB_REDRIVE` com eventId e paymentId. Código de saída 2 indica ausência de identificação confiável ou de registro correspondente na outbox; 3 indica que a cópia pesquisada não estava disponível na DLQ. Uma mensagem sem o MessageId original requer investigação. O redrive requer a retenção da outbox.

## Ensaio automatizado

Em `Pix.Integration.Tests/BrokerRedriveTests`, uma fila exclusiva da fixture recebe um envelope que contradiz a outbox real. O teste confirma a ausência de liquidação, verifica a retenção após um redrive inválido, repara o envelope, observa o ACK de uma reentrega e confronta o débito com o extrato do participante. A conexão usa o RabbitMQ do Compose, a instância SQL de teste e o participante HTTP do laboratório. O teste cria e remove seu banco e suas filas.
