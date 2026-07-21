# fluxo-de-caixa
Estudo de arquitetura

Proposta de arquitetura:

Elementos:
**Frontend React/Angulra** ponto de entrada para a interação do cliente com a API, autenticação, crud de transações e relatórios financeiros;
**API .NET Core** api utilizando clean arquitecture contendo as regras de negócio e comunicação com dependências externas
**CashFlow DB** banco de dados para armazenar as transações financeiras e o registro das mensagens a serem enviadas para o serviço de mensageria
**Outbox Processor** IHostedService em .NET cuja função é processar os registros da tabela Outbox message, e publica-los no serviço de mensageria 
**SERVICE BUS** serviço de mensageria como Azure Service Bus, Rabbit Mq
**Consumer** IHostedService em .NET cuja função é processar as mensagens do serviço de mensageria e atualizar os consolidados para o cliente
**Reporting DB** Banco de dados contendo o consolidade diário e os futuros relatórios para o cliente


Diagrama:
<img width="1772" height="564" alt="image" src="https://github.com/user-attachments/assets/8f67115b-3e12-4130-bde5-05f4fc5f5aa5" />

Etapas:
1. CRUD de transações financeiras, e GET do relatório consolidado diário
2. Persistencia no banco de dados, utilizando o Transactional Outbox pattern - com o objetivo de armazenar a transação financeira, e a mensagem que será enviada para o serviço de mensageria no banco de dados na mesma transação, para previnir os cenários onde a transação financeira é salva no banco, mas a mensagem não é enviada para o serviço de consolidação.
3. Outbox Processor lê os registros da tabela OutboxMessages que ainda não foram processados
4. Outbox Processor envia para o serviço de mensageria uma mensagem com as informações da transação financeira
5. Consumer consome as mensagens do serviço de mensageria
6. Consumer atualiza o Reporting DB de forma atômica permitindo multiplas instâncias processando mensagens ao mesmo tempo:
   a. UPDATE DailyConsolidate SET TotalAmount = TotalAmount + @amount
7. API obtém informações do Reporting DB para exibir os relatórios consolidados para o cliente;

