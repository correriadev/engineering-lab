# Lições Pix — módulos 01 a 05

O [índice](catalog.json) liga cada um dos 91 padrões ao exercício, ao contraexemplo e ao método xUnit que compara os resultados. Abra o projeto de testes no Test Explorer, procure o valor de `testMethod` e execute o caso. As variantes defeituosas ficam junto da asserção que demonstra seu efeito.

| Módulo | Experimento |
|---|---|
| 01 · Iniciação | Reutilizar o Builder e observar o primeiro pagamento. No Step Builder, o teste compila um cliente válido e outro com uma etapa ausente e verifica o diagnóstico C#. |
| 02 · Saldo e limites | Testar o mesmo limite em centavos por regras, interpretador e bytecode. Em Transaction Script, provar o efeito de duas devoluções parciais que ultrapassariam o valor original. |
| 03 · Participante | Exercitar stubs, adaptação de protocolos e correlação de requisições intercaladas. O exemplo de Gateway simula uma escrita seguida de timeout. |
| 04 · Persistência | Abrir bancos SQLite temporários independentes por teste. Duas conexões reproduzem leituras concorrentes da mesma versão. As demonstrações de mapeamento executam SQL dentro da própria fixture para deixar visível a diferença entre os dois esquemas. |
| 05 · Eventos | Interromper a gravação antes do checkpoint de polling, reabrir a conexão e contabilizar os efeitos. Testar também redelivery, atraso da projeção, cancelamento da espera e a saga de liquidação. |

Os exemplos de processo usam relógio, estado e entrega controlados para reproduzir a sequência de interesse. A suíte distribuída do sample exercita os processos e o broker reais. Os testes de custo contam leituras ou desserializações em um dataset fixo e os testes de extensibilidade exercitam mudanças concretas na API dos componentes.
