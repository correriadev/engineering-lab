# Engineering Lab Pix — matriz dos 192 padrões

Cada verbete do índice em inglês está ligado à sua fonte. A matriz indica a prioridade curricular e um exercício Pix. O roteiro complementar detalha o cenário por módulo, a modalidade e o contraexemplo individual. [Índice do catálogo](https://java-design-patterns.com/patterns/)

**Percurso.** 23 fundamentos GoF, 38 da trilha principal, 46 comparativos e 85 eletivos. A prioridade informa a ordem de estudo. A entrada de um padrão no caminho crítico depende do requisito que justificaria seu custo. O perfil principal opera um PSP pagador simulado. Portal, desempenho e topologias alternativas têm fixtures próprias.

## GoF · criação, estrutura e comportamento (23)

| Verbete | Prioridade | Módulo | Aplicação proposta |
| --- | --- | --- | --- |
| [Abstract Factory](https://java-design-patterns.com/patterns/abstract-factory/) | Fundamentos GoF | 01 | Montar famílias compatíveis de iniciador e validador para entrada por chave ou por dados de conta. |
| [Adapter](https://java-design-patterns.com/patterns/adapter/) | Fundamentos GoF | 03 | Traduzir estados do participante simulado e exercitar cada correspondência. |
| [Bridge](https://java-design-patterns.com/patterns/bridge/) | Fundamentos GoF | 01 | Cruzar formato de comprovante com canal de entrega e adicionar um formato. |
| [Builder](https://java-design-patterns.com/patterns/builder/) | Fundamentos GoF | 01 | Montar dois pagamentos com o mesmo builder e alterar o segundo. |
| [Chain of Responsibility](https://java-design-patterns.com/patterns/chain-of-responsibility/) | Fundamentos GoF | 02 | Ordenar validações de valor, saldo e limite e testar exatamente o limite local. |
| [Command](https://java-design-patterns.com/patterns/command/) | Fundamentos GoF | 05 | Registrar um comando de iniciação com dados imutáveis e repetir a mesma intenção. |
| [Composite](https://java-design-patterns.com/patterns/composite/) | Fundamentos GoF | 08 | Somar lotes e sublotes de conciliação em centavos e conferir igualdade com o dataset plano. |
| [Decorator](https://java-design-patterns.com/patterns/decorator/) | Fundamentos GoF | 02 | Medir cada tentativa ao envolver o adaptador com telemetria e repetição. |
| [Facade](https://java-design-patterns.com/patterns/facade/) | Fundamentos GoF | 03 | Oferecer consulta consolidada de pagamento e comprovante com indisponibilidade parcial explícita. |
| [Factory Method](https://java-design-patterns.com/patterns/factory-method/) | Fundamentos GoF | 01 | Adicionar um criador de comprovante compacto mantendo os consumidores existentes. |
| [Flyweight](https://java-design-patterns.com/patterns/flyweight/) | Fundamentos GoF | 08 | Compartilhar metadados imutáveis de participante entre movimentos e medir alocações. |
| [Interpreter](https://java-design-patterns.com/patterns/interpreter/) | Fundamentos GoF | 02 | Interpretar uma gramática restrita para limites fictícios e testar a precedência dos operadores. |
| [Iterator](https://java-design-patterns.com/patterns/iterator/) | Fundamentos GoF | 08 | Percorrer extrato paginado sob inserções simultâneas e conferir IDs de uma janela definida. |
| [Mediator](https://java-design-patterns.com/patterns/mediator/) | Fundamentos GoF | 05 | Coordenar handlers de reserva e consulta preservando limites de responsabilidade. |
| [Memento](https://java-design-patterns.com/patterns/memento/) | Fundamentos GoF | 05 | Restaurar o rascunho da tela de iniciação antes do envio. |
| [Observer](https://java-design-patterns.com/patterns/observer/) | Fundamentos GoF | 05 | Usar observadores locais num painel e isolar falha de um observador opcional. |
| [Prototype](https://java-design-patterns.com/patterns/prototype/) | Fundamentos GoF | 01 | Clonar uma fixture de pagamento para outra conta e comparar as coleções internas. |
| [Proxy](https://java-design-patterns.com/patterns/proxy/) | Fundamentos GoF | 03 | Controlar o acesso ao documento de comprovante e contar leituras repetidas. |
| [Singleton](https://java-design-patterns.com/patterns/singleton/) | Fundamentos GoF | 10 | Comparar um catálogo imutável de códigos com estado global na deduplicação e reiniciar o host. |
| [State](https://java-design-patterns.com/patterns/state/) | Fundamentos GoF | 05 | Simular confirmação tardia e mensagens fora de ordem mantendo estados terminais. |
| [Strategy](https://java-design-patterns.com/patterns/strategy/) | Fundamentos GoF | 02 | Trocar o algoritmo local de decisão de limite mantendo o mesmo contrato de entrada. |
| [Template Method](https://java-design-patterns.com/patterns/template-method/) | Fundamentos GoF | 02 | Reutilizar as etapas de importação de dois formatos de extrato externo. |
| [Visitor](https://java-design-patterns.com/patterns/visitor/) | Fundamentos GoF | 08 | Adicionar auditoria de pagamentos, devoluções e reservas e verificar cobertura por tipo. |

## Entrega confiável e coordenação (14)

| Verbete | Prioridade | Módulo | Aplicação proposta |
| --- | --- | --- | --- |
| [Commander](https://java-design-patterns.com/patterns/commander/) | Experimento comparativo | 05 | Coordenar envio, consulta e retomada de um pagamento e registrar qual passo foi concluído. |
| [Data Bus](https://java-design-patterns.com/patterns/data-bus/) | Experimento comparativo | 05 | Distribuir uma informação de conciliação entre componentes e rastrear seus leitores. |
| [Event Aggregator](https://java-design-patterns.com/patterns/event-aggregator/) | Experimento comparativo | 05 | Assinar atualizações de vários módulos num painel e remover a assinatura ao fechar. |
| [Event-Based Asynchronous](https://java-design-patterns.com/patterns/event-based-asynchronous/) | Experimento comparativo | 05 | Concluir consulta ao participante por evento e cancelar quando expirado o interesse local. |
| [Event-Driven Architecture](https://java-design-patterns.com/patterns/event-driven-architecture/) | Trilha principal | 05 | Publicar a liquidação confirmada e atualizar extrato e aviso de forma independente. |
| [Event Queue](https://java-design-patterns.com/patterns/event-queue/) | Experimento comparativo | 05 | Enfileirar atualizações de status e processá-las com capacidade limitada. |
| [Microservices Idempotent Consumer](https://java-design-patterns.com/patterns/microservices-idempotent-consumer/) | Trilha principal | 05 | Reentregar o evento após commit e antes do ACK e contar um único efeito financeiro local. |
| [Microservices Messaging](https://java-design-patterns.com/patterns/microservices-messaging/) | Trilha principal | 05 | Versionar envelopes entre API e worker e consumir um evento da versão anterior. |
| [Poison Pill](https://java-design-patterns.com/patterns/poison-pill/) | Experimento comparativo | 05 | Encerrar um worker de exportação com mensagem sentinela e conferir itens já aceitos. |
| [Polling Pub/Sub](https://java-design-patterns.com/patterns/polling-publisher/) | Experimento comparativo | 05 | Retomar polling dos eventos a partir de cursor durável e reprocessar uma borda de página. |
| [Publish-Subscribe](https://java-design-patterns.com/patterns/publish-subscribe/) | Trilha principal | 05 | Entregar liquidação a dois assinantes com filas independentes e interromper um deles. |
| [Queue-Based Load Leveling](https://java-design-patterns.com/patterns/queue-based-load-leveling/) | Trilha principal | 07 | Acumular pedidos de comprovante em fila durável e acompanhar o tempo para drenar um pico. |
| [Saga](https://java-design-patterns.com/patterns/saga/) | Trilha principal | 05 | Coordenar a reserva e sua liberação diante de rejeição definitiva e conciliar resultado incerto. |
| [Transactional Outbox](https://java-design-patterns.com/patterns/transactional-outbox/) | Trilha principal | 05 | Encerrar o processo depois de gravar pagamento e outbox e antes da publicação, depois retomar o relay. |

## Resiliência e controle de carga (8)

| Verbete | Prioridade | Módulo | Aplicação proposta |
| --- | --- | --- | --- |
| [Backpressure](https://java-design-patterns.com/patterns/backpressure/) | Trilha principal | 07 | Pausar a entrada de um importador quando seu canal encher e medir a memória máxima. |
| [Circuit Breaker](https://java-design-patterns.com/patterns/circuit-breaker/) | Trilha principal | 07 | Abrir o circuito de consulta do parceiro, avançar relógio e testar a sondagem de recuperação. |
| [Fallback](https://java-design-patterns.com/patterns/fallback/) | Trilha principal | 07 | Mostrar no portal o último estado conhecido com horário e origem. |
| [Bulkhead](https://java-design-patterns.com/patterns/microservices-bulkhead/) | Trilha principal | 07 | Reservar capacidade independente para liquidação e exportação e saturar o exportador. |
| [Load Shedding](https://java-design-patterns.com/patterns/microservices-load-shedding/) | Trilha principal | 07 | Recusar trabalho opcional de exportação sob carga antes de aceitá-lo e medir a recuperação. |
| [Rate Limiting](https://java-design-patterns.com/patterns/rate-limiting-pattern/) | Trilha principal | 07 | Limitar consultas de comprovantes por cliente e testar a fronteira de janela. |
| [Retry](https://java-design-patterns.com/patterns/retry/) | Trilha principal | 07 | Repetir consulta transitória com teto e prazo, mantendo identidade e consultando o resultado do envio incerto. |
| [Throttling](https://java-design-patterns.com/patterns/throttling/) | Experimento comparativo | 07 | Cadenciar exportações para preservar capacidade de processamento de Pix e medir os dois fluxos. |

## Dados, história e concorrência de escrita (20)

| Verbete | Prioridade | Módulo | Aplicação proposta |
| --- | --- | --- | --- |
| [Caching](https://java-design-patterns.com/patterns/caching/) | Trilha principal | 09 | Aquecer o cache apenas da consulta de comprovante e testar TTL, expiração e recomposição. |
| [Command Query Responsibility Segregation (CQRS)](https://java-design-patterns.com/patterns/command-query-responsibility-segregation/) | Trilha principal | 05 | Atrasar a projeção do extrato enquanto a escrita financeira já confirmou e medir a defasagem. |
| [DAO Factory](https://java-design-patterns.com/patterns/dao-factory/) | Estudo eletivo | 04 | Trocar a família de DAOs usada por uma fixture e verificar a semântica transacional. |
| [Data Access Object (DAO)](https://java-design-patterns.com/patterns/data-access-object/) | Experimento comparativo | 04 | Ler e gravar movimentações por acesso a dados explícito e testar limites de consulta. |
| [Data Mapper](https://java-design-patterns.com/patterns/data-mapper/) | Experimento comparativo | 04 | Reconstruir um pagamento a partir de linhas SQL e conferir moeda e versão. |
| [Event Sourcing](https://java-design-patterns.com/patterns/event-sourcing/) | Trilha principal | 05 | Reconstruir uma projeção do pagamento a partir de eventos e conferir o extrato final. |
| [Identity Map](https://java-design-patterns.com/patterns/identity-map/) | Estudo eletivo | 04 | Carregar a mesma reserva duas vezes na unidade de trabalho e comparar as referências. |
| [Lazy Loading](https://java-design-patterns.com/patterns/lazy-loading/) | Estudo eletivo | 04 | Contar consultas ao abrir detalhes de um único Pix e ao listar cem. |
| [Metadata Mapping](https://java-design-patterns.com/patterns/metadata-mapping/) | Estudo eletivo | 04 | Evoluir o mapeamento do identificador externo preservando dados já gravados. |
| [Optimistic Offline Lock](https://java-design-patterns.com/patterns/optimistic-offline-lock/) | Trilha principal | 04 | Disparar duas reservas contra o mesmo saldo e verificar versão e valor final. |
| [Repository](https://java-design-patterns.com/patterns/repository/) | Trilha principal | 04 | Carregar o agregado que controla a reserva e salvar sob concorrência. |
| [Serialized Entity](https://java-design-patterns.com/patterns/serialized-entity/) | Estudo eletivo | 04 | Persistir snapshots de um agregado e testar leitura do formato anterior. |
| [Serialized LOB](https://java-design-patterns.com/patterns/serialized-lob/) | Estudo eletivo | 04 | Guardar envelope externo como documento serializado e medir custo de localizar uma divergência. |
| [Sharding](https://java-design-patterns.com/patterns/sharding/) | Experimento comparativo | 09 | Particionar extratos por conta e demonstrar o custo de conciliar dois participantes ou reparticionar. |
| [Single Table Inheritance](https://java-design-patterns.com/patterns/single-table-inheritance/) | Estudo eletivo | 04 | Mapear pagamento e devolução com discriminador e testar campos obrigatórios por tipo. |
| [Table Inheritance](https://java-design-patterns.com/patterns/table-inheritance/) | Estudo eletivo | 04 | Mapear tipos de movimentação em tabelas relacionadas e contar joins no extrato. |
| [Table Module](https://java-design-patterns.com/patterns/table-module/) | Estudo eletivo | 04 | Conciliar um lote em operações por tabela e comparar resultados com cálculo por item. |
| [Unit of Work](https://java-design-patterns.com/patterns/unit-of-work/) | Trilha principal | 04 | Gravar reserva, pagamento e outbox na mesma transação e abortar antes do commit. |
| [Version Number](https://java-design-patterns.com/patterns/version-number/) | Trilha principal | 04 | Aplicar atualizações de projeção v2 e depois v1, verificando a versão publicada. |
| [Write-Ahead Log](https://java-design-patterns.com/patterns/write-ahead-log/) | Experimento comparativo | 04 | Num armazenamento didático, interromper após gravar o log e antes de aplicar o lançamento e recuperar. |

## Topologia, operação e evolução (10)

| Verbete | Prioridade | Módulo | Aplicação proposta |
| --- | --- | --- | --- |
| [Ambassador](https://java-design-patterns.com/patterns/ambassador/) | Trilha principal | 09 | Acoplar à aplicação um proxy dedicado de saída e medir conexões e tentativas reais. |
| [Fan-Out/Fan-In](https://java-design-patterns.com/patterns/fanout-fanin/) | Experimento comparativo | 07 | Consultar fontes independentes de divergências em paralelo e identificar respostas ausentes. |
| [Feature Toggle](https://java-design-patterns.com/patterns/feature-toggle/) | Trilha principal | 09 | Ativar uma projeção de extrato por coorte estável e comparar respostas antes da promoção. |
| [Health Check](https://java-design-patterns.com/patterns/health-check/) | Trilha principal | 09 | Distinguir prontidão e vivacidade da API e observar o efeito da indisponibilidade do broker. |
| [Leader Election](https://java-design-patterns.com/patterns/leader-election/) | Experimento comparativo | 09 | Tomar a liderança de um conciliador após pausa e impedir escritas do líder antigo com token validado no armazenamento. |
| [Microservices API Gateway](https://java-design-patterns.com/patterns/microservices-api-gateway/) | Experimento comparativo | 09 | Rotear pagamentos e comprovantes no gateway preservando correlação e chave de idempotência. |
| [Microservices Distributed Tracing](https://java-design-patterns.com/patterns/microservices-distributed-tracing/) | Trilha principal | 09 | Propagar contexto entre API, relay e worker com vínculos entre publicação e consumo. |
| [Microservices Log Aggregation](https://java-design-patterns.com/patterns/microservices-log-aggregation/) | Trilha principal | 09 | Reconstruir uma linha do tempo por identidade de pagamento sem registrar dados pessoais. |
| [Microservices Pattern - Self-Registration](https://java-design-patterns.com/patterns/microservices-self-registration/) | Experimento comparativo | 09 | Registrar workers temporários de consulta e retirar registros expirados. |
| [Strangler](https://java-design-patterns.com/patterns/strangler/) | Trilha principal | 09 | Substituir gradualmente a consulta de comprovantes comparando as duas leituras. |

## Domínio, arquitetura e interfaces (31)

| Verbete | Prioridade | Módulo | Aplicação proposta |
| --- | --- | --- | --- |
| [Anti-Corruption Layer](https://java-design-patterns.com/patterns/anti-corruption-layer/) | Trilha principal | 03 | Isolar vocabulário, unidades e erros de dois provedores simulados. |
| [Backends For Frontends](https://java-design-patterns.com/patterns/backends-for-frontends/) | Experimento comparativo | 11 | Oferecer ao app a visão resumida e ao operador a visão de conciliação com os mesmos estados financeiros. |
| [Clean Architecture](https://java-design-patterns.com/patterns/clean-architecture/) | Experimento comparativo | 10 | Impedir em teste de arquitetura que regras de saldo dependam de ASP.NET ou do ORM. |
| [Composite Entity](https://java-design-patterns.com/patterns/composite-entity/) | Estudo eletivo | 04 | Persistir cabeçalho e itens de uma reserva e verificar consistência após abortar a gravação. |
| [Context Object](https://java-design-patterns.com/patterns/context-object/) | Estudo eletivo | 03 | Propagar correlação e prazo da chamada por requisição, incluindo duas simultâneas. |
| [Converter](https://java-design-patterns.com/patterns/converter/) | Estudo eletivo | 01 | Fazer a ida e a volta entre importe externo em centavos e valor interno em reais. |
| [Data Transfer Object (DTO)](https://java-design-patterns.com/patterns/data-transfer-object/) | Experimento comparativo | 03 | Projetar somente os dados pactuados na resposta de consulta ao pagamento. |
| [Dependency Injection](https://java-design-patterns.com/patterns/dependency-injection/) | Trilha principal | 10 | Injetar relógio, repositório e transporte na composição e repetir a mesma janela de falha. |
| [Domain Model](https://java-design-patterns.com/patterns/domain-model/) | Trilha principal | 02 | Modelar reserva, confirmação e liberação com invariantes de saldo. |
| [Gateway](https://java-design-patterns.com/patterns/gateway/) | Trilha principal | 03 | Expor envio e consulta por identidade externa e simular perda de resposta depois do aceite. |
| [Hexagonal Architecture](https://java-design-patterns.com/patterns/hexagonal-architecture/) | Trilha principal | 10 | Rodar a mesma porta de consulta por fixture em memória e adaptador HTTP do simulador. |
| [Immutable](https://java-design-patterns.com/patterns/immutable/) | Experimento comparativo | 01 | Compartilhar entre leitores o snapshot de um pagamento aceito e aplicar uma atualização separada. |
| [Layered Architecture](https://java-design-patterns.com/patterns/layered-architecture/) | Experimento comparativo | 10 | Comparar o caminho de consulta simples em camadas e contar dependências e mapeamentos. |
| [Microservices Aggregator](https://java-design-patterns.com/patterns/microservices-aggregrator/) | Experimento comparativo | 11 | Compor pagamento, comprovante e aviso preservando a origem de cada estado. |
| [Money](https://java-design-patterns.com/patterns/money/) | Trilha principal | 01 | Representar BRL em centavos ou decimal com escala explícita e testar R$ 0,01. |
| [Monolithic Architecture](https://java-design-patterns.com/patterns/monolithic-architecture/) | Trilha principal | 10 | Hospedar módulos de iniciação, saldo e extrato juntos e verificar suas fronteiras. |
| [Notification](https://java-design-patterns.com/patterns/notification/) | Experimento comparativo | 02 | Reunir erros de preenchimento numa resposta de iniciação sem criar pagamento. |
| [Onion Architecture](https://java-design-patterns.com/patterns/onion-architecture/) | Experimento comparativo | 10 | Testar se o caso de uso de reserva continua executável ao substituir toda a camada externa por doubles. |
| [Parameter Object](https://java-design-patterns.com/patterns/parameter-object/) | Estudo eletivo | 01 | Agrupar pagador, destinatário e valor em parâmetros nomeados e testar troca de identidades. |
| [Partial Response](https://java-design-patterns.com/patterns/partial-response/) | Experimento comparativo | 11 | Permitir selecionar campos do extrato e testar a presença de campos obrigatórios e o custo da consulta. |
| [Registry](https://java-design-patterns.com/patterns/registry/) | Experimento comparativo | 09 | Registrar adaptadores de participante por chave e testar colisão e ausência. |
| [Rule Engine](https://java-design-patterns.com/patterns/rule-engine/) | Experimento comparativo | 02 | Versionar uma política local e reprocessar o mesmo exemplo com as duas versões. |
| [Separated Interface](https://java-design-patterns.com/patterns/separated-interface/) | Experimento comparativo | 03 | Definir no consumidor a porta de consulta a liquidação e ligar duas implementações. |
| [Service Layer](https://java-design-patterns.com/patterns/service-layer/) | Experimento comparativo | 10 | Coordenar iniciação com transação local e porta externa através de casos de uso explícitos. |
| [Service Locator](https://java-design-patterns.com/patterns/service-locator/) | Experimento comparativo | 10 | Comparar resolução por localizador e por construtor ao trocar o repositório num teste. |
| [Service Stub](https://java-design-patterns.com/patterns/service-stub/) | Trilha principal | 03 | Programar respostas de rejeição, atraso e campo opcional novo, com casos Bruno correspondentes. |
| [Special Case](https://java-design-patterns.com/patterns/special-case/) | Estudo eletivo | 02 | Modelar resultado externo desconhecido e encaminhá-lo à conciliação. |
| [Specification](https://java-design-patterns.com/patterns/specification/) | Trilha principal | 02 | Compor regras de elegibilidade para reserva e testar centavos na fronteira do limite. |
| [Tolerant Reader](https://java-design-patterns.com/patterns/tolerant-reader/) | Trilha principal | 03 | Ler payload externo com campo adicional e rejeitar ausência de identificador obrigatório. |
| [Transaction Script](https://java-design-patterns.com/patterns/transaction-script/) | Experimento comparativo | 02 | Implementar reserva simples numa transação e medir o diff quando entra devolução parcial. |
| [Value Object](https://java-design-patterns.com/patterns/value-object/) | Trilha principal | 01 | Comparar duas referências de conta pelo mesmo valor normalizado. |

## Execução concorrente e desempenho (27)

| Verbete | Prioridade | Módulo | Aplicação proposta |
| --- | --- | --- | --- |
| [Active Object](https://java-design-patterns.com/patterns/active-object/) | Experimento comparativo | 06 | Serializar comandos de uma conta num objeto ativo e observar backlog e ordem. |
| [Actor Model](https://java-design-patterns.com/patterns/actor-model/) | Experimento comparativo | 06 | Comparar atores por conta com reservas sob trava SQL, incluindo reinício do processo. |
| [Async Method Invocation](https://java-design-patterns.com/patterns/async-method-invocation/) | Experimento comparativo | 06 | Iniciar consulta de conciliação assíncrona e observar conclusão, falha e cancelamento. |
| [Balking](https://java-design-patterns.com/patterns/balking/) | Experimento comparativo | 06 | Recusar um segundo disparo do mesmo lote enquanto o primeiro está ativo. |
| [Callback](https://java-design-patterns.com/patterns/callback/) | Estudo eletivo | 06 | Receber o retorno tardio da consulta e conferir identidade e estado do Pix. |
| [Data Locality](https://java-design-patterns.com/patterns/data-locality/) | Estudo eletivo | 08 | Comparar disposição contígua e objetos dispersos na soma de milhões de movimentos sintéticos. |
| [Dirty Flag](https://java-design-patterns.com/patterns/dirty-flag/) | Experimento comparativo | 08 | Recalcular totais do extrato quando o conjunto de movimentos muda. |
| [Double Buffer](https://java-design-patterns.com/patterns/double-buffer/) | Estudo eletivo | 08 | Construir a próxima imagem do painel e trocá-la de uma vez com leitores ativos. |
| [Double-Checked Locking](https://java-design-patterns.com/patterns/double-checked-locking/) | Experimento comparativo | 06 | Inicializar sob concorrência a tabela imutável de códigos externos e verificar publicação segura. |
| [Fork/Join](https://java-design-patterns.com/patterns/fork-join/) | Experimento comparativo | 06 | Dividir um arquivo de conciliação em blocos e conferir o total com a leitura sequencial. |
| [Game Loop](https://java-design-patterns.com/patterns/game-loop/) | Estudo eletivo | 08 | Avançar relógio virtual do simulador em ticks e reproduzir a mesma sequência de atrasos. |
| [Guarded Suspension](https://java-design-patterns.com/patterns/guarded-suspension/) | Experimento comparativo | 06 | Esperar por um lote disponível com condição, cancelamento e prazo explícitos. |
| [Half-Sync/Half-Async](https://java-design-patterns.com/patterns/half-sync-half-async/) | Estudo eletivo | 06 | Separar recepção assíncrona da fila e aplicação transacional com limite de concorrência. |
| [Leader-Followers](https://java-design-patterns.com/patterns/leader-followers/) | Estudo eletivo | 06 | Alternar o worker que aguarda o próximo item e medir distribuição do trabalho. |
| [Lockable Object](https://java-design-patterns.com/patterns/lockable-object/) | Estudo eletivo | 06 | Proteger em processo um acumulador de teste e repetir com duas instâncias. |
| [MapReduce](https://java-design-patterns.com/patterns/map-reduce/) | Estudo eletivo | 08 | Reduzir somas parciais por participante e comparar centavo a centavo com redução serial. |
| [Master-Worker](https://java-design-patterns.com/patterns/master-worker/) | Experimento comparativo | 06 | Distribuir partições de conciliação e atribuir novamente o trabalho de um worker perdido. |
| [Monitor](https://java-design-patterns.com/patterns/monitor/) | Estudo eletivo | 06 | Acordar leitores quando uma página de extrato fica disponível e validar a condição ao acordar. |
| [Object Pool](https://java-design-patterns.com/patterns/object-pool/) | Experimento comparativo | 06 | Emprestar buffers para exportar extratos e limpar o conteúdo ao devolver. |
| [Pipeline](https://java-design-patterns.com/patterns/pipeline/) | Experimento comparativo | 08 | Ler, validar, agrupar e confrontar o arquivo do parceiro com o razão local. |
| [Producer-Consumer](https://java-design-patterns.com/patterns/producer-consumer/) | Experimento comparativo | 06 | Produzir divergências de conciliação mais rápido do que a gravação e limitar o canal. |
| [Promise](https://java-design-patterns.com/patterns/promise/) | Estudo eletivo | 06 | Representar em Task uma consulta externa e propagar falha, cancelamento e resultado. |
| [Reactor](https://java-design-patterns.com/patterns/reactor/) | Estudo eletivo | 06 | Multiplexar conexões do simulador e medir o efeito de uma operação bloqueante no loop. |
| [Spatial Partition](https://java-design-patterns.com/patterns/spatial-partition/) | Estudo eletivo | 08 | Indexar pontos fictícios de atendimento Pix num mapa de suporte e conferir vizinhos na borda de uma célula. |
| [Thread-Pool Executor](https://java-design-patterns.com/patterns/thread-pool-executor/) | Experimento comparativo | 06 | Limitar workers para exportar comprovantes e medir saturação e tempo de fila. |
| [Thread-Specific Storage](https://java-design-patterns.com/patterns/thread-specific-storage/) | Estudo eletivo | 06 | Comparar dado por thread com contexto por operação em consultas assíncronas concorrentes. |
| [Update Method](https://java-design-patterns.com/patterns/update-method/) | Estudo eletivo | 08 | Atualizar entidades simuladas uma vez por tick e verificar independência da ordem das entidades. |

## Composição, linguagem e testes (39)

| Verbete | Prioridade | Módulo | Aplicação proposta |
| --- | --- | --- | --- |
| [Abstract Document](https://java-design-patterns.com/patterns/abstract-document/) | Estudo eletivo | 01 | Acrescentar metadados opcionais ao comprovante e ler uma versão antiga. |
| [Acyclic Visitor](https://java-design-patterns.com/patterns/acyclic-visitor/) | Estudo eletivo | 08 | Acrescentar análise de divergência para um subtipo de movimento e testar tipos sem esse visitante. |
| [Arrange/Act/Assert](https://java-design-patterns.com/patterns/arrange-act-assert/) | Experimento comparativo | 10 | Nomear preparo, falha injetada e asserção de um Pix duplicado numa fixture de xUnit. |
| [Bytecode](https://java-design-patterns.com/patterns/bytecode/) | Estudo eletivo | 02 | Compilar regras fictícias de limite em instruções e comparar resultados com um interpretador direto. |
| [Collecting Parameter](https://java-design-patterns.com/patterns/collecting-parameter/) | Estudo eletivo | 02 | Coletar todas as inconsistências de um arquivo de conciliação numa passagem. |
| [Collection Pipeline](https://java-design-patterns.com/patterns/collection-pipeline/) | Estudo eletivo | 08 | Filtrar, agrupar e somar movimentos por conta e participante com dataset determinístico. |
| [Combinator](https://java-design-patterns.com/patterns/combinator/) | Estudo eletivo | 02 | Combinar predicados de conta ativa, valor positivo e destinatário válido com tabela verdade. |
| [Component](https://java-design-patterns.com/patterns/component/) | Estudo eletivo | 01 | Compor o simulador com relógio, extrato e transporte substituíveis. |
| [Curiously Recurring Template Pattern (CRTP)](https://java-design-patterns.com/patterns/curiously-recurring-template-pattern/) | Estudo eletivo | 01 | Tipar o retorno fluente em builders especializados de fixtures de Pix e compilar o consumidor. |
| [Currying](https://java-design-patterns.com/patterns/currying/) | Estudo eletivo | 02 | Fixar o limite de um perfil de teste e reutilizar a função para vários montantes. |
| [Delegation](https://java-design-patterns.com/patterns/delegation/) | Estudo eletivo | 10 | Delegar a normalização ao tipo de chave e testar todos os pontos de entrada. |
| [Double Dispatch](https://java-design-patterns.com/patterns/double-dispatch/) | Estudo eletivo | 08 | Cruzar tipo de movimento e tipo de análise e verificar o tratador selecionado. |
| [Dynamic Proxy](https://java-design-patterns.com/patterns/dynamic-proxy/) | Estudo eletivo | 03 | Instrumentar uma consulta ao participante por proxy dinâmico e verificar cancelamento. |
| [Execute Around](https://java-design-patterns.com/patterns/execute-around/) | Estudo eletivo | 10 | Envolver aquisição e liberação de recursos numa execução e lançar erro no meio da conciliação. |
| [Extension Objects](https://java-design-patterns.com/patterns/extension-objects/) | Estudo eletivo | 01 | Oferecer consulta a comprovante em adaptadores que anunciem a capacidade. |
| [Factory](https://java-design-patterns.com/patterns/factory/) | Estudo eletivo | 01 | Criar o tipo de destinatário a partir do modo de iniciação e recusar um modo desconhecido. |
| [Factory Kit](https://java-design-patterns.com/patterns/factory-kit/) | Estudo eletivo | 01 | Montar por perfil a família de adaptadores do simulador e validar o registro na inicialização. |
| [Filterer](https://java-design-patterns.com/patterns/filterer/) | Estudo eletivo | 02 | Filtrar divergências por data e por participante preservando o conjunto original. |
| [Fluent Interface](https://java-design-patterns.com/patterns/fluent-interface/) | Estudo eletivo | 01 | Expressar uma transferência de teste em C# fluente e verificar quais omissões compilam. |
| [Function Composition](https://java-design-patterns.com/patterns/function-composition/) | Estudo eletivo | 02 | Compor normalização, leitura e validação de mensagens e testar entradas incompletas. |
| [Intercepting Filter](https://java-design-patterns.com/patterns/intercepting-filter/) | Estudo eletivo | 11 | Encadear correlação e mascaramento e verificar a ordem em respostas de erro. |
| [Marker Interface](https://java-design-patterns.com/patterns/marker-interface/) | Estudo eletivo | 10 | Marcar mensagens que admitem redrive e exercitar o comportamento de uma nova mensagem. |
| [Monad](https://java-design-patterns.com/patterns/monad/) | Estudo eletivo | 02 | Encadear resultados de resolução de destino e validação de importe e preservar o erro original. |
| [Monostate](https://java-design-patterns.com/patterns/monostate/) | Estudo eletivo | 10 | Executar dois cenários com configurações de participante distintas no mesmo processo. |
| [Multiton](https://java-design-patterns.com/patterns/multiton/) | Estudo eletivo | 10 | Estudar instâncias por participante com expiração e medir cardinalidade do registro. |
| [Mute Idiom](https://java-design-patterns.com/patterns/mute-idiom/) | Estudo eletivo | 10 | Comparar o tratamento de falha num aviso opcional e no lançamento financeiro. |
| [Null Object](https://java-design-patterns.com/patterns/null-object/) | Estudo eletivo | 02 | Usar um notificador neutro quando o canal opcional de aviso estiver desligado. |
| [Object Mother](https://java-design-patterns.com/patterns/object-mother/) | Experimento comparativo | 10 | Criar fixtures legíveis para Pix aceito, rejeitado e em conciliação e verificar independência. |
| [Private Class Data](https://java-design-patterns.com/patterns/private-class-data/) | Estudo eletivo | 01 | Encapsular o saldo reservado e tentar alterá-lo fora das operações do domínio. |
| [Property](https://java-design-patterns.com/patterns/property/) | Estudo eletivo | 01 | Adicionar propriedade opcional a um comprovante e detectar nome ou tipo incorreto. |
| [Resource Acquisition Is Initialization (RAII)](https://java-design-patterns.com/patterns/resource-acquisition-is-initialization/) | Estudo eletivo | 10 | Usar using/await using para fechar recursos de streaming do extrato após cancelamento. |
| [Role Object](https://java-design-patterns.com/patterns/role-object/) | Estudo eletivo | 01 | Usar o mesmo participante fictício como pagador num Pix e recebedor no seguinte. |
| [Servant](https://java-design-patterns.com/patterns/servant/) | Estudo eletivo | 10 | Reutilizar um formatador de identificação mascarada em recibos de tipos distintos. |
| [Step Builder](https://java-design-patterns.com/patterns/step-builder/) | Estudo eletivo | 01 | Exigir origem, destino e valor para construir a intenção e compilar um consumidor incompleto. |
| [Subclass Sandbox](https://java-design-patterns.com/patterns/subclass-sandbox/) | Estudo eletivo | 10 | Oferecer primitivas limitadas para variações do comportamento do participante simulado. |
| [Trampoline](https://java-design-patterns.com/patterns/trampoline/) | Estudo eletivo | 10 | Percorrer uma longa cadeia sintética de referências de conciliação sem estourar a pilha. |
| [Twin](https://java-design-patterns.com/patterns/twin/) | Estudo eletivo | 10 | Dividir por composição um adaptador experimental de comprovante com duas capacidades e comparar a alternativa simples. |
| [Type Object](https://java-design-patterns.com/patterns/type-object/) | Estudo eletivo | 01 | Acrescentar um tipo de canal no cadastro de canais suportados e validar seus atributos. |
| [Virtual Proxy](https://java-design-patterns.com/patterns/virtual-proxy/) | Estudo eletivo | 03 | Adiar a leitura do comprovante completo até o operador abri-lo. |

## Apresentação, sessões e legado (20)

| Verbete | Prioridade | Módulo | Aplicação proposta |
| --- | --- | --- | --- |
| [Bloc](https://java-design-patterns.com/patterns/bloc/) | Estudo eletivo | 11 | Reduzir eventos da tela de Pix a estados de edição, envio e acompanhamento com sequência reproduzível. |
| [Business Delegate](https://java-design-patterns.com/patterns/business-delegate/) | Estudo eletivo | 03 | Delegar consulta de destino em dois canais ao mesmo serviço e comparar respostas. |
| [Client Session](https://java-design-patterns.com/patterns/client-session/) | Estudo eletivo | 11 | Persistir no cliente um rascunho sintético e revalidar os campos no servidor. |
| [Composite View](https://java-design-patterns.com/patterns/composite-view/) | Estudo eletivo | 11 | Compor comprovante e linha do tempo e indicar seção ainda indisponível. |
| [Flux](https://java-design-patterns.com/patterns/flux/) | Estudo eletivo | 11 | Registrar ações do painel e reconstruir a sequência visual de um retorno tardio. |
| [Front Controller](https://java-design-patterns.com/patterns/front-controller/) | Estudo eletivo | 11 | Centralizar o despacho das rotas do portal e testar recurso inexistente. |
| [Microservices Client-Side UI Composition](https://java-design-patterns.com/patterns/microservices-client-side-ui-composition/) | Estudo eletivo | 11 | Montar módulos de extrato e suporte no cliente e parar um módulo durante a consulta. |
| [Model-View-Controller (MVC)](https://java-design-patterns.com/patterns/model-view-controller/) | Estudo eletivo | 11 | Apresentar o comprovante em dois formatos sem duplicar a regra de estado do pagamento. |
| [Model-View-Intent (MVI)](https://java-design-patterns.com/patterns/model-view-intent/) | Estudo eletivo | 11 | Reproduzir intenções de atualizar a tela e ignorar respostas antigas fora de ordem. |
| [Model-View-Presenter (MVP)](https://java-design-patterns.com/patterns/model-view-presenter/) | Estudo eletivo | 11 | Testar o apresentador da conciliação com uma view falsa e casos de ausência de dados. |
| [Model-View-ViewModel](https://java-design-patterns.com/patterns/model-view-viewmodel/) | Estudo eletivo | 11 | Testar binding e habilitação de ações do rascunho e do Pix liquidado. |
| [Naked Objects](https://java-design-patterns.com/patterns/naked-objects/) | Estudo eletivo | 11 | Gerar uma tela administrativa a partir do objeto e comparar quais comandos ficam expostos. |
| [Page Controller](https://java-design-patterns.com/patterns/page-controller/) | Estudo eletivo | 11 | Isolar o fluxo da página de divergências e testar rotas e validação. |
| [Page Object](https://java-design-patterns.com/patterns/page-object/) | Estudo eletivo | 11 | Modelar em Page Object ações de iniciar Pix e consultar comprovante e trocar seletores internos. |
| [Presentation Model](https://java-design-patterns.com/patterns/presentation-model/) | Estudo eletivo | 11 | Derivar um texto de acompanhamento a partir de resultado conhecido e horário da consulta. |
| [Server Session](https://java-design-patterns.com/patterns/server-session/) | Estudo eletivo | 11 | Recuperar o rascunho por sessão e iniciar o mesmo Pix em dois dispositivos com a mesma chave lógica. |
| [Service to Worker](https://java-design-patterns.com/patterns/service-to-worker/) | Estudo eletivo | 11 | Separar despacho, execução de consulta e renderização do portal. |
| [Session Facade](https://java-design-patterns.com/patterns/session-facade/) | Estudo eletivo | 11 | Agrupar operações de leitura de uma sessão de atendimento e medir chamadas de rede. |
| [Template View](https://java-design-patterns.com/patterns/templateview/) | Estudo eletivo | 11 | Renderizar comprovantes de valores pequenos e grandes com cultura pt-BR. |
| [View Helper](https://java-design-patterns.com/patterns/view-helper/) | Estudo eletivo | 11 | Extrair formatação de horário e BRL sem modificar os dados originais. |

## Complementos de arquitetura

| Tema adicional | Exercício prático |
| --- | --- |
| Sidecar | Anexar coletor em contêiner auxiliar ao Pod da API. Ao escalar de uma para duas réplicas, contar dois auxiliares. Reiniciar um coletor, manter o Pix rastreável pelo razão e medir lacunas de telemetria. |
| Inbox transacional | Consumir o mesmo eventId em paralelo. Confirmar em uma transação SQL tanto a unicidade por consumidor quanto o lançamento local. |
| Dead-letter e redrive | Isolar mensagem incompatível, reprocessá-la após correção, preservar identidade e conferir a sequência de estados do Pix. |
| Idempotência de comando HTTP | Usar escopo cliente e operação, chave estável e hash de conteúdo. Repetir conteúdo idêntico ou divergente e documentar a janela de retenção. |
| Fencing | Dar a liderança a outro conciliador após expirar a concessão e submeter escrita atrasada com token antigo. |
| Evolução do contrato de evento | Testar produtor novo com consumidor anterior e replay do esquema antigo, preservando identidade e significado. |

[Sidecar no Kubernetes](https://kubernetes.io/docs/concepts/workloads/pods/sidecar-containers/)
