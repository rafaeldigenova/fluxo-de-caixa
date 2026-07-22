- Não está explicito nos requisitos qual a margem de tempo aceitável para o cliente entre o cadastro de uma movimentação financeira e o cálculo do consolidado, algumas possibilidades seriam:
   1. Imediata: no momento do cadastro da movimentação financeira, na mesma transação do SQL podemos mandar um update na tabela do consolidado usando "update totalAmount = totalAmount + @amount";
      - Prós: velocidade para implementar, simplicidade na manutenção, lógica concentrada na API, sem necessidade de serviços externos.
      - Contras: caso o domínio evolua podemos precisar avançar para implantações mais complexas, só temos a possibilidade de escalar a API e o banco.
   2. Eventualmente consistente: conforme as trasações são criadas podemos publicar mensagem em um serviço de mensageria, que delega o calculo do consolidado para aplicações consumidoras **(Opção escolhida)**;
      - Prós: sistema robusto, pronto para escalar tanto no lado da API, quanto dos consumers, possibilidade de manter um DB principal e um de Relatórios, pronto para adicionar novas funcionalidades complexas, controle da escalabilidade em cada ponta do processo.
      - Contras: implementação inicial mais demorada, complexidade na manutenção e curva de aprendizado.
   3. Calculada sob demanda, um endpoint de calculo de consolidado, onde mantemos a data do ultimo calculo e apresentamos o valor consolidado com a observação "atualizado em {updatedAt}";
      - Prós: velocidade para implementar, controle do usuário de acordo com a sua necessidade, processamento apenas quando necessário.
      - Contras: Saldo não está disponível por padrão, necessidade de interação do usuário, conforme o banco cresce o calculo pode demorar um pouco o que pode frustrar o usuário.
   4. Calculada no fim do dia, um IHostedService que realiza o calculo durante a madrugada, o cliente sempre tem acesso ao valor fechado do dia anterior.
      - Prós: velocidade para implementar, fácil manutenção.
      - Contras: Cliente tem acesso apenas ao saldo do dia anterior.

O enunciado ao descrever "...Em dias de picos, o serviço de consolidado diário recebe 50 requisições por segundo..." indica que a solução esperada se parece mais com a 2. Eventualmente consistente, onde cada cadastro de movimentação financeira vira uma requisição para o serviço de consolidação do saldo diário. Portanto optei por desenhar a arquitetura pensando nesse cenário, em um cenário real gostaria de pesar com os stakeholders os prós e contras das outras opções por acreditar que podemos atender o cliente com uma solução mais simples e barata. E se necessário evoluir no futuro.
  
Proposta de arquitetura:

Diagrama:
<img width="2393" height="939" alt="image" src="https://github.com/user-attachments/assets/80e745b7-cf4b-4b03-a01c-578abd1c5321" />

Elementos:
- **Frontend React/Angular** ponto de entrada para a interação do cliente com a API, autenticação, crud de transações e relatórios financeiros;
- **API .NET Core** api utilizando clean arquitecture contendo as regras de negócio e comunicação com dependências externas;
- **CashFlow DB** banco de dados para armazenar as transações financeiras e o registro das mensagens a serem enviadas para o serviço de mensageria;
- **Outbox Processor** IHostedService em .NET cuja função é processar os registros da tabela Outbox message, e publica-los no serviço de mensageria; 
- **SERVICE BUS** serviço de mensageria como Azure Service Bus, Rabbit Mq;
- **Consumer** IHostedService em .NET cuja função é processar as mensagens do serviço de mensageria e atualizar os consolidados para o cliente;
- **Reporting DB** Banco de dados contendo o consolidade diário e os futuros relatórios para o cliente.

Etapas:
1. CRUD de transações financeiras, e GET do relatório consolidado diário, passa por um Api.Gateway como Nginx para fazer o load balance;
2. Persistencia no banco de dados, utilizando o Transactional Outbox pattern - com o objetivo de armazenar a transação financeira, e a mensagem que será enviada para o serviço de mensageria no banco de dados na mesma transação, para previnir os cenários onde a transação financeira é salva no banco, mas a mensagem não é enviada para o serviço de consolidação;
3. Outbox Processor lê os registros da tabela OutboxMessages que ainda não foram processados;
4. Outbox Processor envia para o serviço de mensageria uma mensagem com as informações da transação financeira;
5. Consumer consome as mensagens do serviço de mensageria;
6. Consumer atualiza o Reporting DB de forma atômica permitindo multiplas instâncias processando mensagens ao mesmo tempo:
   a. UPDATE DailyConsolidate SET TotalAmount = TotalAmount + @amount
7. API obtém informações do Reporting DB para exibir os relatórios consolidados para o cliente;

Como executar o projeto local:
1. Executar o Docker Desktop;
2. A partir da raiz do repositório, executar: ``` cd Api/Docker && docker compose up ```
3. Uma vez que o docker termine a instalação, a partir da raiz do repo, executar: ``` cd LoadTest && dotnet run -c Release ``` para executar um teste de cargar e ver como o sistema performa local

Próximos passos
- Adicionar autenticação e autorização
- Adicionar testes unitários e integrados
