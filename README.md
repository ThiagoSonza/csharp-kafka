# Kafka Integration

Exemplo de integração assíncrona entre uma API produtora e um worker consumidor usando Apache Kafka, .NET 10 e Silverback. O repositório está organizado como um monorepo: os componentes relacionados ficam juntos e compartilham contratos e configurações por meio de uma biblioteca .NET.

## Arquitetura

```text
Cliente HTTP
    |
    v
KakfaIntegration.Producer (API ASP.NET Core)
    | publica OrderCreated / OrderCancelled
    v
Apache Kafka
    | tópicos OrderCreated / OrderCancelled
    v
KakfaIntegration.Consumer (Worker)
```

`backend/src/KafkaIntegration` contém os contratos, as fatias de domínio e as configurações compartilhadas. A API e o worker referenciam esss projeto. A solution `backend/src/KafkaIntegration.slnx` lista os dois executáveis.

Atualmente, os records das mensagens também estão declarados no projeto Consumer para desserialização. Essas definições devem permanecer compatíveis com as mensagens produzidas; consolidá-las em um contrato único é uma possível evolução da solução.

### Organização por Vertical Slice

As funcionalidades de domínio ficam agrupadas por caso de uso, em vez de separar toda a aplicação por camadas técnicas. Por exemplo:

```text
KafkaIntegration/
  Domain/
    Orders/
      Features/
        CreateOrder/
        CancelOrder/
```

Cada fatia concentra os elementos ligados à funcionalidade, como endpoint, request e mensagem. As extensões, configuração e as abstrações compartilhadas permanecem nos projeto comum `backend/src/KafkaIntegration`. Ao adicionar uma funcionalidade, mantenha seus contratos e comportamento próximos da respectiva feature e conecte-os à API ou ao consumidor conforme necessário.

## Projetos

| Projeto                     | Responsabilidade                                                         | README                                                                |
| --------------------------- | ------------------------------------------------------------------------ | --------------------------------------------------------------------- |
| `KafkaIntegration`          | Biblioteca compartilhada: contratos, features de pedidos e configurações | [README do KafkaIntegration](backend/src/KafkaIntegration/README.md)  |
| `KakfaIntegration.Producer` | API HTTP que publica mensagens nos tópicos Kafka                         | [README do Producer](backend/src/KakfaIntegration.Producer/README.md) |
| `KakfaIntegration.Consumer` | Worker que consome mensagens de pedidos                                  | [README do Consumer](backend/src/KakfaIntegration.Consumer/README.md) |

O nome `KakfaIntegration` dos executáveis está grafado assim no código e nos caminhos do repositório; os comandos abaixo usam os nomes existentes.

## Requisitos

- Docker Desktop (ou Docker Engine) em execução.
- Portas `9092`, `8080`, `3000`, `3100`, `4317`, `4318`, `58080`, `8081`, `8889` e `9090` disponíveis.

Confira se o Docker está disponível:

```powershell
docker --version
```

## Executar localmente

Execute os comandos a partir da raiz do repositório. O Compose constrói e inicia o Kafka, a API Producer, o worker Consumer, a interface Kafka e os serviços de observabilidade:

```powershell
docker compose -f backend\src\docker-compose.yaml up --build -d
```

A API e o Swagger ficam em `http://localhost:8080/swagger`. A interface Kafka fica em `http://localhost:58080` e o Grafana em `http://localhost:3000`.

### Exercitar o fluxo de pedidos

1. Acesse o [Swagger](http://localhost:8080/swagger).
2. Expanda `POST /create-order`, clique em **Try it out** e informe este payload:

```json
{
  "description": "Pedido de teste",
  "price": 49.9,
  "quantity": 1,
  "customerId": "cliente-001"
}
```

3. Clique em **Execute**. A resposta contém o ID gerado para o pedido.
4. Para cancelar, expanda `DELETE /cancel-order/{orderId}`, clique em **Try it out**, informe o ID retornado no campo `orderId` e clique em **Execute**.

## Configuração

No Compose, os projetos executam em `Production` e usam os serviços Kafka e OpenTelemetry definidos na stack. As configurações de conexão e telemetria estão em `appsettings.json`; o Compose fornece o endereço do broker compatível com a rede containerizada.

As configurações de Kafka incluem os tópicos, os nomes dos tipos de mensagem, o grupo do consumidor e as tentativas de retry.

## Testes

Não há projetos de teste presentes no repositório no momento. Quando forem adicionados, documente aqui os comandos de execução e os pré-requisitos de infraestrutura de cada suíte.
