# Engineering Lab Pix — roteiro de aplicação

O laboratório acompanha um PSP pagador fictício, uma contraparte simulada e o extrato de conciliação. Cada linha abaixo descreve um par implementável em C# e aponta o verbete original. As 192 entradas do catálogo foram distribuídas por 11 áreas. O caso de estudo, os contraexemplos e as prioridades são escolhas do laboratório. [Catálogo Java Design Patterns](https://java-design-patterns.com/patterns/)

**Como executar uma lição.** Escrever a mesma fixture para a implementação de referência e para o contraexemplo. Primeiro verificar o comportamento comum. Depois induzir a mudança ou a falha e observar uma propriedade específica. O teste do contraexemplo passa quando demonstra o defeito esperado. Para extensibilidade, anexar o diff da mesma mudança. Para desempenho, executar com a mesma carga e comparar resultados corretos antes de medir tempo.

**Modalidades.** “Candidata à referência” identifica um uso no sample ou na sua suíte quando a necessidade aparecer. “Variante do caso de uso” compara duas implementações na mesma fronteira. “Experimento isolado” usa uma fixture própria, inclusive para algoritmos ou apresentações pouco naturais na jornada principal. “Contraste dirigido” permite explorar as condições em que um padrão traz um custo particular.

**Organização.** A API, os workers e o simulador formam um único produto de estudo. As variantes habitam `lessons/<capacidade>/<padrao>/`. A suíte xUnit é descoberta no IDE e no CI. O Allure permite navegar por capacidade, padrão e variante. A matriz complementar organiza as mesmas entradas por família e prioridade.

## Módulos

| Módulo | Entradas |
| --- | --- |
| 01 · Iniciação e comprovante | 22 |
| 02 · Saldo, limites e validação | 19 |
| 03 · Participante e diretório simulados | 13 |
| 04 · Razão, reserva e persistência | 17 |
| 05 · Liquidação, eventos e conciliação | 20 |
| 06 · Concorrência e processamento de extrato | 19 |
| 07 · Capacidade e dependências lentas | 10 |
| 08 · Fechamento e simulação em memória | 15 |
| 09 · Operação e topologia | 12 |
| 10 · Princípios e composição em C# | 22 |
| 11 · Portal do pagador e da conciliação | 23 |

## 01 · Iniciação e comprovante

Construir duas intenções por chave ou conta com valor e identidade próprios. Os campos opcionais do comprovante podem evoluir.

**Prova do módulo.** Reusar uma origem, alterar o segundo Pix e comparar o primeiro campo a campo. Testar valores monetários nos limites e compilar os exemplos com passos obrigatórios.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Abstract Document](https://java-design-patterns.com/patterns/abstract-document/) | Experimento isolado | Acrescentar metadados opcionais ao comprovante e ler uma versão antiga. | Guardar o valor principal em propriedade de tipo livre. |
| [Abstract Factory](https://java-design-patterns.com/patterns/abstract-factory/) | Experimento isolado | Montar famílias compatíveis de iniciador e validador para entrada por chave ou por dados de conta. | Combinar validador de chave com iniciador por conta. |
| [Bridge](https://java-design-patterns.com/patterns/bridge/) | Variante do caso de uso | Cruzar formato de comprovante com canal de entrega e adicionar um formato. | Criar uma subclasse por combinação. |
| [Builder](https://java-design-patterns.com/patterns/builder/) | Candidata à referência | Montar dois pagamentos com o mesmo builder e alterar o segundo. | Compartilhar a lista mutável de dados adicionais. |
| [Component](https://java-design-patterns.com/patterns/component/) | Experimento isolado | Compor o simulador com relógio, extrato e transporte substituíveis. | Acoplar avanço do relógio ao envio de dinheiro. |
| [Converter](https://java-design-patterns.com/patterns/converter/) | Candidata à referência | Fazer a ida e a volta entre importe externo em centavos e valor interno em reais. | Dividir por cem duas vezes. |
| [Curiously Recurring Template Pattern (CRTP)](https://java-design-patterns.com/patterns/curiously-recurring-template-pattern/) | Experimento isolado | Tipar o retorno fluente em builders especializados de fixtures de Pix e compilar o consumidor. | Espalhar casts após cada passo. |
| [Extension Objects](https://java-design-patterns.com/patterns/extension-objects/) | Experimento isolado | Oferecer consulta a comprovante em adaptadores que anunciem a capacidade. | Obrigar todos os adaptadores a lançar exceção na consulta. |
| [Factory](https://java-design-patterns.com/patterns/factory/) | Experimento isolado | Criar o tipo de destinatário a partir do modo de iniciação e recusar um modo desconhecido. | Interpretar um modo desconhecido como conta válida. |
| [Factory Kit](https://java-design-patterns.com/patterns/factory-kit/) | Variante do caso de uso | Montar por perfil a família de adaptadores do simulador e validar o registro na inicialização. | Descobrir adaptador ausente depois de reservar o saldo. |
| [Factory Method](https://java-design-patterns.com/patterns/factory-method/) | Experimento isolado | Adicionar um criador de comprovante compacto mantendo os consumidores existentes. | Copiar a seleção de classe para todos os canais. |
| [Fluent Interface](https://java-design-patterns.com/patterns/fluent-interface/) | Variante do caso de uso | Expressar uma transferência de teste em C# fluente e verificar quais omissões compilam. | Preencher o valor ausente com zero silenciosamente. |
| [Immutable](https://java-design-patterns.com/patterns/immutable/) | Candidata à referência | Compartilhar entre leitores o snapshot de um pagamento aceito e aplicar uma atualização separada. | Mutar o mesmo snapshot por referência. |
| [Money](https://java-design-patterns.com/patterns/money/) | Candidata à referência | Representar BRL em centavos ou decimal com escala explícita e testar R$ 0,01. | Usar ponto flutuante binário para acumular débitos. |
| [Parameter Object](https://java-design-patterns.com/patterns/parameter-object/) | Candidata à referência | Agrupar pagador, destinatário e valor em parâmetros nomeados e testar troca de identidades. | Passar três strings posicionais intercambiáveis. |
| [Private Class Data](https://java-design-patterns.com/patterns/private-class-data/) | Variante do caso de uso | Encapsular o saldo reservado e tentar alterá-lo fora das operações do domínio. | Expor um setter público para reserva. |
| [Property](https://java-design-patterns.com/patterns/property/) | Experimento isolado | Adicionar propriedade opcional a um comprovante e detectar nome ou tipo incorreto. | Usar dicionário aberto para campos financeiros obrigatórios. |
| [Prototype](https://java-design-patterns.com/patterns/prototype/) | Variante do caso de uso | Clonar uma fixture de pagamento para outra conta e comparar as coleções internas. | Compartilhar estado entre o original e o clone. |
| [Role Object](https://java-design-patterns.com/patterns/role-object/) | Variante do caso de uso | Usar o mesmo participante fictício como pagador num Pix e recebedor no seguinte. | Criar duas identidades divergentes para o mesmo participante. |
| [Step Builder](https://java-design-patterns.com/patterns/step-builder/) | Variante do caso de uso | Exigir origem, destino e valor para construir a intenção e compilar um consumidor incompleto. | Permitir construir a intenção antes da identificação do destino. |
| [Type Object](https://java-design-patterns.com/patterns/type-object/) | Variante do caso de uso | Acrescentar um tipo de canal no cadastro de canais suportados e validar seus atributos. | Representar comportamento financeiro complexo por flags incompatíveis. |
| [Value Object](https://java-design-patterns.com/patterns/value-object/) | Candidata à referência | Comparar duas referências de conta pelo mesmo valor normalizado. | Usar igualdade de referência para decidir se os destinos coincidem. |

## 02 · Saldo, limites e validação

Reservar R$ 80 contra R$ 100 disponíveis e decidir uma segunda solicitação. Tratar a política de limite como regra fictícia e versionada.

**Prova do módulo.** Rodar exemplos abaixo, acima e exatamente no limite contra uma tabela de decisão independente. Conferir motivo da rejeição e saldo final.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Bytecode](https://java-design-patterns.com/patterns/bytecode/) | Experimento isolado | Compilar regras fictícias de limite em instruções e comparar resultados com um interpretador direto. | Aceitar instrução desconhecida como aprovação. |
| [Chain of Responsibility](https://java-design-patterns.com/patterns/chain-of-responsibility/) | Candidata à referência | Ordenar validações de valor, saldo e limite e testar exatamente o limite local. | Permitir que um elo dispense uma regra obrigatória. |
| [Collecting Parameter](https://java-design-patterns.com/patterns/collecting-parameter/) | Variante do caso de uso | Coletar todas as inconsistências de um arquivo de conciliação numa passagem. | Perder o pagamento associado a cada erro. |
| [Combinator](https://java-design-patterns.com/patterns/combinator/) | Variante do caso de uso | Combinar predicados de conta ativa, valor positivo e destinatário válido com tabela verdade. | Trocar AND por OR numa composição aninhada. |
| [Currying](https://java-design-patterns.com/patterns/currying/) | Variante do caso de uso | Fixar o limite de um perfil de teste e reutilizar a função para vários montantes. | Capturar o limite num singleton mutável. |
| [Decorator](https://java-design-patterns.com/patterns/decorator/) | Variante do caso de uso | Medir cada tentativa ao envolver o adaptador com telemetria e repetição. | Contar a operação lógica como uma única tentativa de transporte. |
| [Domain Model](https://java-design-patterns.com/patterns/domain-model/) | Candidata à referência | Modelar reserva, confirmação e liberação com invariantes de saldo. | Permitir que um setter transforme reserva em saldo disponível. |
| [Filterer](https://java-design-patterns.com/patterns/filterer/) | Variante do caso de uso | Filtrar divergências por data e por participante preservando o conjunto original. | Alterar a coleção ao montar o segundo filtro. |
| [Function Composition](https://java-design-patterns.com/patterns/function-composition/) | Variante do caso de uso | Compor normalização, leitura e validação de mensagens e testar entradas incompletas. | Alterar o valor ao normalizar texto. |
| [Interpreter](https://java-design-patterns.com/patterns/interpreter/) | Experimento isolado | Interpretar uma gramática restrita para limites fictícios e testar a precedência dos operadores. | Avaliar regras da esquerda para a direita ignorando parênteses. |
| [Monad](https://java-design-patterns.com/patterns/monad/) | Variante do caso de uso | Encadear resultados de resolução de destino e validação de importe e preservar o erro original. | Converter qualquer falha num destinatário padrão. |
| [Notification](https://java-design-patterns.com/patterns/notification/) | Candidata à referência | Reunir erros de preenchimento numa resposta de iniciação sem criar pagamento. | Parar na primeira inconsistência e ainda reservar saldo. |
| [Null Object](https://java-design-patterns.com/patterns/null-object/) | Experimento isolado | Usar um notificador neutro quando o canal opcional de aviso estiver desligado. | Usar um participante neutro que confirma liquidação ao ficar indisponível. |
| [Rule Engine](https://java-design-patterns.com/patterns/rule-engine/) | Variante do caso de uso | Versionar uma política local e reprocessar o mesmo exemplo com as duas versões. | Depender da política atual para explicar uma autorização antiga. |
| [Special Case](https://java-design-patterns.com/patterns/special-case/) | Experimento isolado | Modelar resultado externo desconhecido e encaminhá-lo à conciliação. | Interpretar ausência de resposta como rejeição definitiva. |
| [Specification](https://java-design-patterns.com/patterns/specification/) | Candidata à referência | Compor regras de elegibilidade para reserva e testar centavos na fronteira do limite. | Duplicar condições divergentes entre API e worker. |
| [Strategy](https://java-design-patterns.com/patterns/strategy/) | Candidata à referência | Trocar o algoritmo local de decisão de limite mantendo o mesmo contrato de entrada. | Espalhar seleção do algoritmo entre controladores. |
| [Template Method](https://java-design-patterns.com/patterns/template-method/) | Variante do caso de uso | Reutilizar as etapas de importação de dois formatos de extrato externo. | Permitir que uma especialização pule a validação do lote. |
| [Transaction Script](https://java-design-patterns.com/patterns/transaction-script/) | Variante do caso de uso | Implementar reserva simples numa transação e medir o diff quando entra devolução parcial. | Duplicar a regra de saldo em cada script. |

## 03 · Participante e diretório simulados

Resolver um destino e enviar uma instrução ao participante externo com contrato próprio do laboratório. Traduzir aceites, rejeições e respostas inconclusivas.

**Prova do módulo.** Confrontar payload real e exemplos fixados na coleção Bruno. Campo opcional extra deve ser aceito. Identidade ausente deve impedir confirmação financeira.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Adapter](https://java-design-patterns.com/patterns/adapter/) | Candidata à referência | Traduzir estados do participante simulado e exercitar cada correspondência. | Mapear um código novo para liquidado por padrão. |
| [Anti-Corruption Layer](https://java-design-patterns.com/patterns/anti-corruption-layer/) | Candidata à referência | Isolar vocabulário, unidades e erros de dois provedores simulados. | Deixar códigos do parceiro decidirem as transições no domínio. |
| [Business Delegate](https://java-design-patterns.com/patterns/business-delegate/) | Experimento isolado | Delegar consulta de destino em dois canais ao mesmo serviço e comparar respostas. | Repetir seleção do parceiro em cada canal. |
| [Context Object](https://java-design-patterns.com/patterns/context-object/) | Experimento isolado | Propagar correlação e prazo da chamada por requisição, incluindo duas simultâneas. | Guardar a correlação atual numa variável global. |
| [Data Transfer Object (DTO)](https://java-design-patterns.com/patterns/data-transfer-object/) | Candidata à referência | Projetar somente os dados pactuados na resposta de consulta ao pagamento. | Serializar a entidade de persistência como resposta. |
| [Dynamic Proxy](https://java-design-patterns.com/patterns/dynamic-proxy/) | Experimento isolado | Instrumentar uma consulta ao participante por proxy dinâmico e verificar cancelamento. | Engolir exceções de transporte na interceptação. |
| [Facade](https://java-design-patterns.com/patterns/facade/) | Candidata à referência | Oferecer consulta consolidada de pagamento e comprovante com indisponibilidade parcial explícita. | Fabricar um comprovante para esconder indisponibilidade. |
| [Gateway](https://java-design-patterns.com/patterns/gateway/) | Candidata à referência | Expor envio e consulta por identidade externa e simular perda de resposta depois do aceite. | Gerar uma nova identidade de pagamento a cada tentativa. |
| [Proxy](https://java-design-patterns.com/patterns/proxy/) | Variante do caso de uso | Controlar o acesso ao documento de comprovante e contar leituras repetidas. | Cachear uma resposta sob uma chave comum a todos os pagamentos. |
| [Separated Interface](https://java-design-patterns.com/patterns/separated-interface/) | Candidata à referência | Definir no consumidor a porta de consulta a liquidação e ligar duas implementações. | Importar a biblioteca do simulador no domínio. |
| [Service Stub](https://java-design-patterns.com/patterns/service-stub/) | Candidata à referência | Programar respostas de rejeição, atraso e campo opcional novo, com casos Bruno correspondentes. | Manter stub e cliente no mesmo erro de interpretação do contrato. |
| [Tolerant Reader](https://java-design-patterns.com/patterns/tolerant-reader/) | Candidata à referência | Ler payload externo com campo adicional e rejeitar ausência de identificador obrigatório. | Ignorar qualquer erro de desserialização. |
| [Virtual Proxy](https://java-design-patterns.com/patterns/virtual-proxy/) | Experimento isolado | Adiar a leitura do comprovante completo até o operador abri-lo. | Carregar anexos de todos os itens do extrato ao listar a página. |

## 04 · Razão, reserva e persistência

Gravar a intenção, a reserva e o evento, preservar o histórico e impedir que duas reservas gastem o mesmo disponível.

**Prova do módulo.** Com duas conexões SQL independentes, liberar uma barreira simultânea, conferir reservas e razão no armazenamento persistente e repetir após reiniciar o host.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Composite Entity](https://java-design-patterns.com/patterns/composite-entity/) | Experimento isolado | Persistir cabeçalho e itens de uma reserva e verificar consistência após abortar a gravação. | Salvar filhos em commits separados. |
| [DAO Factory](https://java-design-patterns.com/patterns/dao-factory/) | Experimento isolado | Trocar a família de DAOs usada por uma fixture e verificar a semântica transacional. | Misturar conexões de perfis diferentes na mesma unidade de trabalho. |
| [Data Access Object (DAO)](https://java-design-patterns.com/patterns/data-access-object/) | Experimento isolado | Ler e gravar movimentações por acesso a dados explícito e testar limites de consulta. | Fazer o DAO decidir se o pagamento pode ser liquidado. |
| [Data Mapper](https://java-design-patterns.com/patterns/data-mapper/) | Candidata à referência | Reconstruir um pagamento a partir de linhas SQL e conferir moeda e versão. | Perder escala ou identidade na reidratação. |
| [Identity Map](https://java-design-patterns.com/patterns/identity-map/) | Experimento isolado | Carregar a mesma reserva duas vezes na unidade de trabalho e comparar as referências. | Deixar o mapa sobreviver entre requisições. |
| [Lazy Loading](https://java-design-patterns.com/patterns/lazy-loading/) | Experimento isolado | Contar consultas ao abrir detalhes de um único Pix e ao listar cem. | Introduzir uma consulta oculta por linha de extrato. |
| [Metadata Mapping](https://java-design-patterns.com/patterns/metadata-mapping/) | Experimento isolado | Evoluir o mapeamento do identificador externo preservando dados já gravados. | Quebrar leitura histórica ao renomear uma coluna. |
| [Optimistic Offline Lock](https://java-design-patterns.com/patterns/optimistic-offline-lock/) | Candidata à referência | Disparar duas reservas contra o mesmo saldo e verificar versão e valor final. | Fazer ambas lerem saldo disponível e sobrescrever a primeira escrita. |
| [Repository](https://java-design-patterns.com/patterns/repository/) | Candidata à referência | Carregar o agregado que controla a reserva e salvar sob concorrência. | Expor tabelas em consultas que burlam a regra de saldo. |
| [Serialized Entity](https://java-design-patterns.com/patterns/serialized-entity/) | Experimento isolado | Persistir snapshots de um agregado e testar leitura do formato anterior. | Acoplar o nome CLR à identidade persistida. |
| [Serialized LOB](https://java-design-patterns.com/patterns/serialized-lob/) | Variante do caso de uso | Guardar envelope externo como documento serializado e medir custo de localizar uma divergência. | Usar o blob como única fonte pesquisável de movimentações. |
| [Single Table Inheritance](https://java-design-patterns.com/patterns/single-table-inheritance/) | Experimento isolado | Mapear pagamento e devolução com discriminador e testar campos obrigatórios por tipo. | Aceitar registros híbridos impossíveis no domínio. |
| [Table Inheritance](https://java-design-patterns.com/patterns/table-inheritance/) | Experimento isolado | Mapear tipos de movimentação em tabelas relacionadas e contar joins no extrato. | Permitir linha especializada sem registro base correspondente. |
| [Table Module](https://java-design-patterns.com/patterns/table-module/) | Variante do caso de uso | Conciliar um lote em operações por tabela e comparar resultados com cálculo por item. | Atualizar linhas por data sem restringir participante. |
| [Unit of Work](https://java-design-patterns.com/patterns/unit-of-work/) | Candidata à referência | Gravar reserva, pagamento e outbox na mesma transação e abortar antes do commit. | Confirmar a reserva antes de persistir o evento. |
| [Version Number](https://java-design-patterns.com/patterns/version-number/) | Candidata à referência | Aplicar atualizações de projeção v2 e depois v1, verificando a versão publicada. | Aceitar a última mensagem recebida como a mais recente. |
| [Write-Ahead Log](https://java-design-patterns.com/patterns/write-ahead-log/) | Experimento isolado | Num armazenamento didático, interromper após gravar o log e antes de aplicar o lançamento e recuperar. | Confirmar escrita ao cliente antes da persistência do registro necessário ao replay. |

## 05 · Liquidação, eventos e conciliação

Separar o aceite pelo PSP, a execução na fronteira simulada e o conhecimento do resultado. A resposta pode se perder após o efeito externo.

**Prova do módulo.** Capturar intenção, extrato externo, razão e projeção antes e depois da retomada. Contar efeitos por identidade e conferir o montante.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Command](https://java-design-patterns.com/patterns/command/) | Candidata à referência | Registrar um comando de iniciação com dados imutáveis e repetir a mesma intenção. | Gerar outro identificador lógico ao enfileirar novamente. |
| [Command Query Responsibility Segregation (CQRS)](https://java-design-patterns.com/patterns/command-query-responsibility-segregation/) | Candidata à referência | Atrasar a projeção do extrato enquanto a escrita financeira já confirmou e medir a defasagem. | Consultar a projeção atrasada para autorizar gasto. |
| [Commander](https://java-design-patterns.com/patterns/commander/) | Variante do caso de uso | Coordenar envio, consulta e retomada de um pagamento e registrar qual passo foi concluído. | Reexecutar desde o primeiro passo após qualquer falha. |
| [Data Bus](https://java-design-patterns.com/patterns/data-bus/) | Experimento isolado | Distribuir uma informação de conciliação entre componentes e rastrear seus leitores. | Colocar saldo mutável num barramento global compartilhado. |
| [Event Aggregator](https://java-design-patterns.com/patterns/event-aggregator/) | Experimento isolado | Assinar atualizações de vários módulos num painel e remover a assinatura ao fechar. | Acumular assinantes duplicados a cada abertura. |
| [Event Queue](https://java-design-patterns.com/patterns/event-queue/) | Experimento isolado | Enfileirar atualizações de status e processá-las com capacidade limitada. | Confiar na fila volátil como único registro de dinheiro movimentado. |
| [Event Sourcing](https://java-design-patterns.com/patterns/event-sourcing/) | Variante do caso de uso | Reconstruir uma projeção do pagamento a partir de eventos e conferir o extrato final. | Reenviar a transferência financeira durante o replay. |
| [Event-Based Asynchronous](https://java-design-patterns.com/patterns/event-based-asynchronous/) | Experimento isolado | Concluir consulta ao participante por evento e cancelar quando expirado o interesse local. | Tratar cancelamento da espera como cancelamento do Pix. |
| [Event-Driven Architecture](https://java-design-patterns.com/patterns/event-driven-architecture/) | Candidata à referência | Publicar a liquidação confirmada e atualizar extrato e aviso de forma independente. | Fazer o lançamento depender do sucesso do aviso. |
| [Mediator](https://java-design-patterns.com/patterns/mediator/) | Variante do caso de uso | Coordenar handlers de reserva e consulta preservando limites de responsabilidade. | Concentrar regras financeiras num mediador universal. |
| [Memento](https://java-design-patterns.com/patterns/memento/) | Variante do caso de uso | Restaurar o rascunho da tela de iniciação antes do envio. | Oferecer desfazer local para um Pix já liquidado. |
| [Microservices Idempotent Consumer](https://java-design-patterns.com/patterns/microservices-idempotent-consumer/) | Candidata à referência | Reentregar o evento após commit e antes do ACK e contar um único efeito financeiro local. | Registrar a deduplicação em memória ou em commit separado do efeito. |
| [Microservices Messaging](https://java-design-patterns.com/patterns/microservices-messaging/) | Candidata à referência | Versionar envelopes entre API e worker e consumir um evento da versão anterior. | Identificar uma entrega pelo horário de chegada. |
| [Observer](https://java-design-patterns.com/patterns/observer/) | Variante do caso de uso | Usar observadores locais num painel e isolar falha de um observador opcional. | Fazer uma exceção visual abortar a persistência. |
| [Poison Pill](https://java-design-patterns.com/patterns/poison-pill/) | Experimento isolado | Encerrar um worker de exportação com mensagem sentinela e conferir itens já aceitos. | Encerrar todos os consumidores com itens ainda sem destino. |
| [Polling Pub/Sub](https://java-design-patterns.com/patterns/polling-publisher/) | Variante do caso de uso | Retomar polling dos eventos a partir de cursor durável e reprocessar uma borda de página. | Avançar o cursor antes de consolidar resultados. |
| [Publish-Subscribe](https://java-design-patterns.com/patterns/publish-subscribe/) | Candidata à referência | Entregar liquidação a dois assinantes com filas independentes e interromper um deles. | Competir pela mesma fila esperando que ambos recebam tudo. |
| [Saga](https://java-design-patterns.com/patterns/saga/) | Candidata à referência | Coordenar a reserva e sua liberação diante de rejeição definitiva e conciliar resultado incerto. | Liberar saldo por timeout após o participante já ter liquidado. |
| [State](https://java-design-patterns.com/patterns/state/) | Candidata à referência | Simular confirmação tardia e mensagens fora de ordem mantendo estados terminais. | Rebaixar um Pix liquidado para pendente por mensagem atrasada. |
| [Transactional Outbox](https://java-design-patterns.com/patterns/transactional-outbox/) | Candidata à referência | Encerrar o processo depois de gravar pagamento e outbox e antes da publicação, depois retomar o relay. | Gravar pagamento e publicar no broker como duas escritas independentes. |

## 06 · Concorrência e processamento de extrato

Um extrato volumoso chega enquanto a API aceita novos pagamentos. Rodar os exercícios com filas limitadas, cancelamento e ordem controlada.

**Prova do módulo.** Usar o mesmo arquivo com identificadores e somas conhecidos. Comparar completude, fila, memória e tempo para recuperar após interromper um worker.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Active Object](https://java-design-patterns.com/patterns/active-object/) | Experimento isolado | Serializar comandos de uma conta num objeto ativo e observar backlog e ordem. | Executar por fora da fila uma liberação concorrente. |
| [Actor Model](https://java-design-patterns.com/patterns/actor-model/) | Experimento isolado | Comparar atores por conta com reservas sob trava SQL, incluindo reinício do processo. | Assumir que a caixa postal em memória torna a reserva durável. |
| [Async Method Invocation](https://java-design-patterns.com/patterns/async-method-invocation/) | Experimento isolado | Iniciar consulta de conciliação assíncrona e observar conclusão, falha e cancelamento. | Descartar a tarefa e perder o erro da consulta. |
| [Balking](https://java-design-patterns.com/patterns/balking/) | Experimento isolado | Recusar um segundo disparo do mesmo lote enquanto o primeiro está ativo. | Descartar silenciosamente outro lote legítimo do mesmo dia. |
| [Callback](https://java-design-patterns.com/patterns/callback/) | Experimento isolado | Receber o retorno tardio da consulta e conferir identidade e estado do Pix. | Associar o callback ao último Pix iniciado na sessão. |
| [Double-Checked Locking](https://java-design-patterns.com/patterns/double-checked-locking/) | Experimento isolado | Inicializar sob concorrência a tabela imutável de códigos externos e verificar publicação segura. | Publicar uma tabela parcialmente inicializada. |
| [Fork/Join](https://java-design-patterns.com/patterns/fork-join/) | Experimento isolado | Dividir um arquivo de conciliação em blocos e conferir o total com a leitura sequencial. | Partir uma linha ao meio ou somar duas vezes a fronteira. |
| [Guarded Suspension](https://java-design-patterns.com/patterns/guarded-suspension/) | Experimento isolado | Esperar por um lote disponível com condição, cancelamento e prazo explícitos. | Manter uma trava financeira enquanto espera a rede. |
| [Half-Sync/Half-Async](https://java-design-patterns.com/patterns/half-sync-half-async/) | Experimento isolado | Separar recepção assíncrona da fila e aplicação transacional com limite de concorrência. | Abrir uma transação SQL para cada mensagem antes de haver capacidade. |
| [Leader-Followers](https://java-design-patterns.com/patterns/leader-followers/) | Experimento isolado | Alternar o worker que aguarda o próximo item e medir distribuição do trabalho. | Manter a liderança durante todo o processamento e bloquear recepção. |
| [Lockable Object](https://java-design-patterns.com/patterns/lockable-object/) | Experimento isolado | Proteger em processo um acumulador de teste e repetir com duas instâncias. | Confiar na trava de objeto para coordenar saldos em processos distintos. |
| [Master-Worker](https://java-design-patterns.com/patterns/master-worker/) | Experimento isolado | Distribuir partições de conciliação e atribuir novamente o trabalho de um worker perdido. | Marcar a partição concluída na distribuição. |
| [Monitor](https://java-design-patterns.com/patterns/monitor/) | Experimento isolado | Acordar leitores quando uma página de extrato fica disponível e validar a condição ao acordar. | Usar o sinal como prova de que há dados para cada leitor. |
| [Object Pool](https://java-design-patterns.com/patterns/object-pool/) | Experimento isolado | Emprestar buffers para exportar extratos e limpar o conteúdo ao devolver. | Entregar dados do extrato anterior ao próximo consumidor. |
| [Producer-Consumer](https://java-design-patterns.com/patterns/producer-consumer/) | Variante do caso de uso | Produzir divergências de conciliação mais rápido do que a gravação e limitar o canal. | Usar fila em memória sem limite para o arquivo inteiro. |
| [Promise](https://java-design-patterns.com/patterns/promise/) | Variante do caso de uso | Representar em Task uma consulta externa e propagar falha, cancelamento e resultado. | Completar a mesma promessa como sucesso em todo timeout. |
| [Reactor](https://java-design-patterns.com/patterns/reactor/) | Experimento isolado | Multiplexar conexões do simulador e medir o efeito de uma operação bloqueante no loop. | Executar I/O síncrono demorado dentro do tratador de eventos. |
| [Thread-Pool Executor](https://java-design-patterns.com/patterns/thread-pool-executor/) | Experimento isolado | Limitar workers para exportar comprovantes e medir saturação e tempo de fila. | Enfileirar trabalho sem limite no pool compartilhado da API. |
| [Thread-Specific Storage](https://java-design-patterns.com/patterns/thread-specific-storage/) | Experimento isolado | Comparar dado por thread com contexto por operação em consultas assíncronas concorrentes. | Usar a thread atual para identificar o pagamento após um await. |

## 07 · Capacidade e dependências lentas

Saturar a exportação de comprovantes enquanto pagamentos são aceitos. Em outro teste, interromper somente a consulta de status do parceiro.

**Prova do módulo.** Registrar por operação o volume aceito, rejeitado, pendente, concluído, p95 e o backlog. Repetir com o mesmo perfil de carga.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Backpressure](https://java-design-patterns.com/patterns/backpressure/) | Variante do caso de uso | Pausar a entrada de um importador quando seu canal encher e medir a memória máxima. | Continuar lendo todo o extrato com o consumidor parado. |
| [Bulkhead](https://java-design-patterns.com/patterns/microservices-bulkhead/) | Variante do caso de uso | Reservar capacidade independente para liquidação e exportação e saturar o exportador. | Fazer relatórios pesados esgotarem todas as conexões do caminho de pagamento. |
| [Circuit Breaker](https://java-design-patterns.com/patterns/circuit-breaker/) | Candidata à referência | Abrir o circuito de consulta do parceiro, avançar relógio e testar a sondagem de recuperação. | Continuar chamando um parceiro indisponível a cada leitura. |
| [Fallback](https://java-design-patterns.com/patterns/fallback/) | Candidata à referência | Mostrar no portal o último estado conhecido com horário e origem. | Exibir liquidado como resposta padrão quando o parceiro está fora. |
| [Fan-Out/Fan-In](https://java-design-patterns.com/patterns/fanout-fanin/) | Variante do caso de uso | Consultar fontes independentes de divergências em paralelo e identificar respostas ausentes. | Somar resposta incompleta como se representasse o fechamento inteiro. |
| [Load Shedding](https://java-design-patterns.com/patterns/microservices-load-shedding/) | Experimento isolado | Recusar trabalho opcional de exportação sob carga antes de aceitá-lo e medir a recuperação. | Descartar pagamentos já aceitos para aliviar a fila. |
| [Queue-Based Load Leveling](https://java-design-patterns.com/patterns/queue-based-load-leveling/) | Variante do caso de uso | Acumular pedidos de comprovante em fila durável e acompanhar o tempo para drenar um pico. | Absorver o pico em memória e perder os pedidos no reinício. |
| [Rate Limiting](https://java-design-patterns.com/patterns/rate-limiting-pattern/) | Variante do caso de uso | Limitar consultas de comprovantes por cliente e testar a fronteira de janela. | Usar limite compartilhado que um cliente consome em nome de todos. |
| [Retry](https://java-design-patterns.com/patterns/retry/) | Candidata à referência | Repetir consulta transitória com teto e prazo, mantendo identidade e consultando o resultado do envio incerto. | Repetir débito em camadas com nova identidade a cada tentativa. |
| [Throttling](https://java-design-patterns.com/patterns/throttling/) | Variante do caso de uso | Cadenciar exportações para preservar capacidade de processamento de Pix e medir os dois fluxos. | Atrasar o thread da API com espera bloqueante. |

## 08 · Fechamento e simulação em memória

Confrontar razão e extrato por participante. Preparar um dataset com duplicata de mensagem, devolução parcial, pagamento distinto de mesmo valor e divergência real.

**Prova do módulo.** A fixture calcula o gabarito em centavos antes de carregar os dados. Medir primeiro a correção e depois o custo. O mapa de atendimento e o relógio por ticks são experimentos auxiliares.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Acyclic Visitor](https://java-design-patterns.com/patterns/acyclic-visitor/) | Experimento isolado | Acrescentar análise de divergência para um subtipo de movimento e testar tipos sem esse visitante. | Exigir alteração de todos os visitadores a cada nova análise opcional. |
| [Collection Pipeline](https://java-design-patterns.com/patterns/collection-pipeline/) | Experimento isolado | Filtrar, agrupar e somar movimentos por conta e participante com dataset determinístico. | Eliminar pagamentos legítimos de mesmo valor ao deduplicar. |
| [Composite](https://java-design-patterns.com/patterns/composite/) | Variante do caso de uso | Somar lotes e sublotes de conciliação em centavos e conferir igualdade com o dataset plano. | Incluir o mesmo sublote duas vezes na árvore. |
| [Data Locality](https://java-design-patterns.com/patterns/data-locality/) | Experimento isolado | Comparar disposição contígua e objetos dispersos na soma de milhões de movimentos sintéticos. | Atribuir ganho de desempenho a uma versão que leu menos registros. |
| [Dirty Flag](https://java-design-patterns.com/patterns/dirty-flag/) | Variante do caso de uso | Recalcular totais do extrato quando o conjunto de movimentos muda. | Esquecer de invalidar o total ao incorporar devolução. |
| [Double Buffer](https://java-design-patterns.com/patterns/double-buffer/) | Experimento isolado | Construir a próxima imagem do painel e trocá-la de uma vez com leitores ativos. | Exibir contagens de dois instantes como um mesmo fechamento. |
| [Double Dispatch](https://java-design-patterns.com/patterns/double-dispatch/) | Experimento isolado | Cruzar tipo de movimento e tipo de análise e verificar o tratador selecionado. | Despachar todo subtipo pelo comportamento genérico incorreto. |
| [Flyweight](https://java-design-patterns.com/patterns/flyweight/) | Experimento isolado | Compartilhar metadados imutáveis de participante entre movimentos e medir alocações. | Compartilhar também o valor individual do Pix. |
| [Game Loop](https://java-design-patterns.com/patterns/game-loop/) | Experimento isolado | Avançar relógio virtual do simulador em ticks e reproduzir a mesma sequência de atrasos. | Usar o relógio da máquina para decidir quando a fixture liquida. |
| [Iterator](https://java-design-patterns.com/patterns/iterator/) | Variante do caso de uso | Percorrer extrato paginado sob inserções simultâneas e conferir IDs de uma janela definida. | Paginar com ordem instável e perder ou repetir linhas. |
| [MapReduce](https://java-design-patterns.com/patterns/map-reduce/) | Experimento isolado | Reduzir somas parciais por participante e comparar centavo a centavo com redução serial. | Somar tentativas de entrega como pagamentos distintos. |
| [Pipeline](https://java-design-patterns.com/patterns/pipeline/) | Variante do caso de uso | Ler, validar, agrupar e confrontar o arquivo do parceiro com o razão local. | Publicar um fechamento antes de saber se o arquivo terminou. |
| [Spatial Partition](https://java-design-patterns.com/patterns/spatial-partition/) | Experimento isolado | Indexar pontos fictícios de atendimento Pix num mapa de suporte e conferir vizinhos na borda de uma célula. | Buscar apenas na célula atual e omitir o ponto mais próximo. |
| [Update Method](https://java-design-patterns.com/patterns/update-method/) | Experimento isolado | Atualizar entidades simuladas uma vez por tick e verificar independência da ordem das entidades. | Usar a posição na lista para definir a ordem da liquidação real. |
| [Visitor](https://java-design-patterns.com/patterns/visitor/) | Variante do caso de uso | Adicionar auditoria de pagamentos, devoluções e reservas e verificar cobertura por tipo. | Ignorar um novo tipo e publicar total incorreto sem aviso. |

## 09 · Operação e topologia

Subir duas réplicas e correlacionar o mesmo Pix durante troca de líder, renovação de cache e indisponibilidade do coletor.

**Prova do módulo.** Reiniciar um processo de cada vez. Conferir saúde dos demais, quantidade de efeitos, token de liderança e lacunas de observabilidade.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Ambassador](https://java-design-patterns.com/patterns/ambassador/) | Experimento isolado | Acoplar à aplicação um proxy dedicado de saída e medir conexões e tentativas reais. | Configurar repetição no proxy e no cliente sem orçamento conjunto. |
| [Caching](https://java-design-patterns.com/patterns/caching/) | Candidata à referência | Aquecer o cache apenas da consulta de comprovante e testar TTL, expiração e recomposição. | Autorizar gasto com o saldo obtido de um cache atrasado. |
| [Feature Toggle](https://java-design-patterns.com/patterns/feature-toggle/) | Candidata à referência | Ativar uma projeção de extrato por coorte estável e comparar respostas antes da promoção. | Alternar a implementação no meio de uma mesma operação financeira. |
| [Health Check](https://java-design-patterns.com/patterns/health-check/) | Candidata à referência | Distinguir prontidão e vivacidade da API e observar o efeito da indisponibilidade do broker. | Derrubar a API em loop mesmo quando a outbox aceita novas gravações. |
| [Leader Election](https://java-design-patterns.com/patterns/leader-election/) | Experimento isolado | Tomar a liderança de um conciliador após pausa e impedir escritas do líder antigo com token validado no armazenamento. | Aceitar a escrita de quem já perdeu a concessão. |
| [Microservices API Gateway](https://java-design-patterns.com/patterns/microservices-api-gateway/) | Variante do caso de uso | Rotear pagamentos e comprovantes no gateway preservando correlação e chave de idempotência. | Gerar outra chave ao encaminhar uma mesma iniciação. |
| [Microservices Distributed Tracing](https://java-design-patterns.com/patterns/microservices-distributed-tracing/) | Candidata à referência | Propagar contexto entre API, relay e worker com vínculos entre publicação e consumo. | Criar traces desconexos que impedem localizar o evento reentregue. |
| [Microservices Log Aggregation](https://java-design-patterns.com/patterns/microservices-log-aggregation/) | Candidata à referência | Reconstruir uma linha do tempo por identidade de pagamento sem registrar dados pessoais. | Usar só timestamp para unir logs de pagamentos concorrentes. |
| [Microservices Pattern - Self-Registration](https://java-design-patterns.com/patterns/microservices-self-registration/) | Experimento isolado | Registrar workers temporários de consulta e retirar registros expirados. | Continuar enviando consultas a instâncias que já terminaram. |
| [Registry](https://java-design-patterns.com/patterns/registry/) | Variante do caso de uso | Registrar adaptadores de participante por chave e testar colisão e ausência. | Escolher o último registro duplicado silenciosamente. |
| [Sharding](https://java-design-patterns.com/patterns/sharding/) | Experimento isolado | Particionar extratos por conta e demonstrar o custo de conciliar dois participantes ou reparticionar. | Escolher uma partição por valor e concentrar transferências populares. |
| [Strangler](https://java-design-patterns.com/patterns/strangler/) | Variante do caso de uso | Substituir gradualmente a consulta de comprovantes comparando as duas leituras. | Duplicar a escrita de pagamentos para validar a migração. |

## 10 · Princípios e composição em C#

Trocar o transporte e o relógio sem alterar a regra de saldo. Trabalhar OOP, SRP, OCP, LSP, ISP, DIP, injeção de dependências e referências entre projetos.

**Prova do módulo.** Um teste de arquitetura verifica a direção das dependências. Suítes compartilhadas exercitam substituibilidade. Experimentos com estado global rodam também em paralelo.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Arrange/Act/Assert](https://java-design-patterns.com/patterns/arrange-act-assert/) | Candidata à referência | Nomear preparo, falha injetada e asserção de um Pix duplicado numa fixture de xUnit. | Misturar várias falhas de transporte e inferir uma causa única. |
| [Clean Architecture](https://java-design-patterns.com/patterns/clean-architecture/) | Experimento isolado | Impedir em teste de arquitetura que regras de saldo dependam de ASP.NET ou do ORM. | Passar entidades HTTP ao núcleo financeiro. |
| [Delegation](https://java-design-patterns.com/patterns/delegation/) | Experimento isolado | Delegar a normalização ao tipo de chave e testar todos os pontos de entrada. | Copiar a normalização em cada adaptador. |
| [Dependency Injection](https://java-design-patterns.com/patterns/dependency-injection/) | Candidata à referência | Injetar relógio, repositório e transporte na composição e repetir a mesma janela de falha. | Criar dependências reais dentro da regra de reserva. |
| [Execute Around](https://java-design-patterns.com/patterns/execute-around/) | Experimento isolado | Envolver aquisição e liberação de recursos numa execução e lançar erro no meio da conciliação. | Manter conexão aberta depois de exceção. |
| [Hexagonal Architecture](https://java-design-patterns.com/patterns/hexagonal-architecture/) | Candidata à referência | Rodar a mesma porta de consulta por fixture em memória e adaptador HTTP do simulador. | Modelar o núcleo a partir do JSON do parceiro. |
| [Layered Architecture](https://java-design-patterns.com/patterns/layered-architecture/) | Experimento isolado | Comparar o caminho de consulta simples em camadas e contar dependências e mapeamentos. | Permitir salto da apresentação para a tabela de reservas. |
| [Marker Interface](https://java-design-patterns.com/patterns/marker-interface/) | Experimento isolado | Marcar mensagens que admitem redrive e exercitar o comportamento de uma nova mensagem. | Interpretar a marca como prova suficiente de idempotência financeira. |
| [Monolithic Architecture](https://java-design-patterns.com/patterns/monolithic-architecture/) | Candidata à referência | Hospedar módulos de iniciação, saldo e extrato juntos e verificar suas fronteiras. | Autorizar cada módulo a escrever diretamente nas tabelas dos demais. |
| [Monostate](https://java-design-patterns.com/patterns/monostate/) | Contraste dirigido | Executar dois cenários com configurações de participante distintas no mesmo processo. | Compartilhar campos estáticos entre objetos aparentemente independentes. |
| [Multiton](https://java-design-patterns.com/patterns/multiton/) | Experimento isolado | Estudar instâncias por participante com expiração e medir cardinalidade do registro. | Manter uma instância eterna para cada identificador recebido. |
| [Mute Idiom](https://java-design-patterns.com/patterns/mute-idiom/) | Contraste dirigido | Comparar o tratamento de falha num aviso opcional e no lançamento financeiro. | Suprimir indiscriminadamente as exceções de persistência. |
| [Object Mother](https://java-design-patterns.com/patterns/object-mother/) | Variante do caso de uso | Criar fixtures legíveis para Pix aceito, rejeitado e em conciliação e verificar independência. | Reutilizar a mesma conta mutável em testes paralelos. |
| [Onion Architecture](https://java-design-patterns.com/patterns/onion-architecture/) | Experimento isolado | Testar se o caso de uso de reserva continua executável ao substituir toda a camada externa por doubles. | Colocar tipos do ORM no contrato mais interno e exigir banco no teste da regra. |
| [Resource Acquisition Is Initialization (RAII)](https://java-design-patterns.com/patterns/resource-acquisition-is-initialization/) | Experimento isolado | Usar using/await using para fechar recursos de streaming do extrato após cancelamento. | Deixar leitores abertos quando o operador cancela. |
| [Servant](https://java-design-patterns.com/patterns/servant/) | Experimento isolado | Reutilizar um formatador de identificação mascarada em recibos de tipos distintos. | Empurrar mutação de saldo para um utilitário sem dono. |
| [Service Layer](https://java-design-patterns.com/patterns/service-layer/) | Candidata à referência | Coordenar iniciação com transação local e porta externa através de casos de uso explícitos. | Acumular consulta, apresentação e persistência numa classe universal. |
| [Service Locator](https://java-design-patterns.com/patterns/service-locator/) | Contraste dirigido | Comparar resolução por localizador e por construtor ao trocar o repositório num teste. | Descobrir a dependência de saldo só em tempo de execução. |
| [Singleton](https://java-design-patterns.com/patterns/singleton/) | Experimento isolado | Comparar um catálogo imutável de códigos com estado global na deduplicação e reiniciar o host. | Usar singleton em memória como histórico durável de efeitos. |
| [Subclass Sandbox](https://java-design-patterns.com/patterns/subclass-sandbox/) | Experimento isolado | Oferecer primitivas limitadas para variações do comportamento do participante simulado. | Permitir que a subclasse altere diretamente o razão do PSP. |
| [Trampoline](https://java-design-patterns.com/patterns/trampoline/) | Experimento isolado | Percorrer uma longa cadeia sintética de referências de conciliação sem estourar a pilha. | Usar recursão sem limite nem detecção de ciclos. |
| [Twin](https://java-design-patterns.com/patterns/twin/) | Experimento isolado | Dividir por composição um adaptador experimental de comprovante com duas capacidades e comparar a alternativa simples. | Manter dois objetos gêmeos com estado de pagamento divergente. |

## 11 · Portal do pagador e da conciliação

Projetar no mesmo produto a consulta pelo pagador e, em perfil de estudo, a visão do operador com ausências e divergências explícitas.

**Prova do módulo.** Fixar o contrato HTTP, caracterizar o estado da tela e cobrir uma jornada pela fronteira de navegador. Respostas atrasadas não podem substituir uma confirmação mais recente.

| Padrão e fonte | Modalidade | Experimento Pix | Contraexemplo a construir |
| --- | --- | --- | --- |
| [Backends For Frontends](https://java-design-patterns.com/patterns/backends-for-frontends/) | Experimento isolado | Oferecer ao app a visão resumida e ao operador a visão de conciliação com os mesmos estados financeiros. | Reimplementar a decisão de liquidação em cada backend. |
| [Bloc](https://java-design-patterns.com/patterns/bloc/) | Experimento isolado | Reduzir eventos da tela de Pix a estados de edição, envio e acompanhamento com sequência reproduzível. | Permitir que um clique repetido regenere a intenção em voo. |
| [Client Session](https://java-design-patterns.com/patterns/client-session/) | Experimento isolado | Persistir no cliente um rascunho sintético e revalidar os campos no servidor. | Aceitar saldo ou autorização fornecidos pelo navegador. |
| [Composite View](https://java-design-patterns.com/patterns/composite-view/) | Experimento isolado | Compor comprovante e linha do tempo e indicar seção ainda indisponível. | Ocultar a confirmação já existente quando falhar uma seção secundária. |
| [Flux](https://java-design-patterns.com/patterns/flux/) | Experimento isolado | Registrar ações do painel e reconstruir a sequência visual de um retorno tardio. | Permitir mutações diretas no estado vistas apenas por um componente. |
| [Front Controller](https://java-design-patterns.com/patterns/front-controller/) | Variante do caso de uso | Centralizar o despacho das rotas do portal e testar recurso inexistente. | Encerrar no controle central as regras de devolução. |
| [Intercepting Filter](https://java-design-patterns.com/patterns/intercepting-filter/) | Candidata à referência | Encadear correlação e mascaramento e verificar a ordem em respostas de erro. | Registrar o payload original antes de aplicar o mascaramento. |
| [Microservices Aggregator](https://java-design-patterns.com/patterns/microservices-aggregrator/) | Variante do caso de uso | Compor pagamento, comprovante e aviso preservando a origem de cada estado. | Tratar a falha do serviço de avisos como pagamento recusado. |
| [Microservices Client-Side UI Composition](https://java-design-patterns.com/patterns/microservices-client-side-ui-composition/) | Experimento isolado | Montar módulos de extrato e suporte no cliente e parar um módulo durante a consulta. | Fazer o extrato depender do carregamento de todo o painel de suporte. |
| [Model-View-Controller (MVC)](https://java-design-patterns.com/patterns/model-view-controller/) | Experimento isolado | Apresentar o comprovante em dois formatos sem duplicar a regra de estado do pagamento. | Calcular o estado terminal na view. |
| [Model-View-Intent (MVI)](https://java-design-patterns.com/patterns/model-view-intent/) | Experimento isolado | Reproduzir intenções de atualizar a tela e ignorar respostas antigas fora de ordem. | Sobrescrever o resultado confirmado com a resposta de uma consulta anterior. |
| [Model-View-Presenter (MVP)](https://java-design-patterns.com/patterns/model-view-presenter/) | Experimento isolado | Testar o apresentador da conciliação com uma view falsa e casos de ausência de dados. | Exigir navegador para verificar cada regra de apresentação. |
| [Model-View-ViewModel](https://java-design-patterns.com/patterns/model-view-viewmodel/) | Experimento isolado | Testar binding e habilitação de ações do rascunho e do Pix liquidado. | Usar somente o estado de um botão como regra de autorização. |
| [Naked Objects](https://java-design-patterns.com/patterns/naked-objects/) | Experimento isolado | Gerar uma tela administrativa a partir do objeto e comparar quais comandos ficam expostos. | Expor setters de saldo e estado como ações de atendimento. |
| [Page Controller](https://java-design-patterns.com/patterns/page-controller/) | Experimento isolado | Isolar o fluxo da página de divergências e testar rotas e validação. | Copiar a regra de resolução de divergências para cada página. |
| [Page Object](https://java-design-patterns.com/patterns/page-object/) | Experimento isolado | Modelar em Page Object ações de iniciar Pix e consultar comprovante e trocar seletores internos. | Colocar asserções financeiras num helper que sempre passa. |
| [Partial Response](https://java-design-patterns.com/patterns/partial-response/) | Variante do caso de uso | Permitir selecionar campos do extrato e testar a presença de campos obrigatórios e o custo da consulta. | Carregar todos os documentos para depois descartar os campos. |
| [Presentation Model](https://java-design-patterns.com/patterns/presentation-model/) | Experimento isolado | Derivar um texto de acompanhamento a partir de resultado conhecido e horário da consulta. | Apresentar sucesso financeiro quando só houve aceite local. |
| [Server Session](https://java-design-patterns.com/patterns/server-session/) | Experimento isolado | Recuperar o rascunho por sessão e iniciar o mesmo Pix em dois dispositivos com a mesma chave lógica. | Usar o ID de sessão como identidade do pagamento. |
| [Service to Worker](https://java-design-patterns.com/patterns/service-to-worker/) | Experimento isolado | Separar despacho, execução de consulta e renderização do portal. | Executar uma nova movimentação durante a renderização. |
| [Session Facade](https://java-design-patterns.com/patterns/session-facade/) | Experimento isolado | Agrupar operações de leitura de uma sessão de atendimento e medir chamadas de rede. | Manter transação financeira aberta durante a sessão do operador. |
| [Template View](https://java-design-patterns.com/patterns/templateview/) | Experimento isolado | Renderizar comprovantes de valores pequenos e grandes com cultura pt-BR. | Converter valor formatado em texto de volta para contabilização. |
| [View Helper](https://java-design-patterns.com/patterns/view-helper/) | Experimento isolado | Extrair formatação de horário e BRL sem modificar os dados originais. | Colocar regras de transição financeira no helper da view. |

## Exercícios complementares

| Tema | Experimento | Contraexemplo |
| --- | --- | --- |
| Sidecar | Anexar coletor em contêiner auxiliar ao Pod da API. Ao escalar de uma para duas réplicas, contar dois auxiliares. Reiniciar um coletor, manter o Pix rastreável pelo razão e medir lacunas de telemetria. | Embutir o exportador bloqueante na transação financeira. |
| Inbox transacional | Consumir o mesmo eventId em paralelo. Confirmar em uma transação SQL tanto a unicidade por consumidor quanto o lançamento local. | Persistir o marcador antes do lançamento e perder o efeito após uma queda. |
| Dead-letter e redrive | Isolar mensagem incompatível, reprocessá-la após correção, preservar identidade e conferir a sequência de estados do Pix. | Reenfileirar indefinidamente ou trocar a identidade para contornar a deduplicação. |
| Idempotência de comando HTTP | Usar escopo cliente e operação, chave estável e hash de conteúdo. Repetir conteúdo idêntico ou divergente e documentar a janela de retenção. | Confundir duas transferências legítimas de mesmo valor com uma retentativa. |
| Fencing | Dar a liderança a outro conciliador após expirar a concessão e submeter escrita atrasada com token antigo. | Permitir que o líder antigo sobrescreva a conciliação mais recente. |
| Evolução do contrato de evento | Testar produtor novo com consumidor anterior e replay do esquema antigo, preservando identidade e significado. | Reutilizar um campo publicado com outra unidade monetária. |

## Ordem sugerida para começar

1. Iniciar um Pix com saldo sintético e escrever as propriedades de Money, reserva e identidade. Criar também uma transferência distinta de mesmo valor e destino.
2. Publicar via Outbox, simular perda da resposta após liquidação externa e conciliar pelo mesmo identificador. Contar o lançamento no razão e consultar o extrato independente do simulador.
3. Provocar reentrega depois do commit e antes do ACK. Devolver parte do valor numa operação nova e observar o pagamento original.
4. Atrasar a projeção do extrato, saturar a exportação e reiniciar o sidecar de telemetria. Investigar disponibilidade, correção e visibilidade em três exercícios distintos.
