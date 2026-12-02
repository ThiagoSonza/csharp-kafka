# KakfaIntegration.Consumer

Worker .NET que se inscreve nos tópicos de pedidos do Apache Kafka, desserializa as mensagens com Silverback e executa os subscribers registrados.

## Mensagens consumidas

| Tópico           | Tipo de mensagem        | Subscriber                 |
| ---------------- | ----------------------- | -------------------------- |
| `OrderCreated`   | `OrderCreatedMessage`   | `OrderCreatedSubscriber`   |
| `OrderCancelled` | `OrderCancelledMessage` | `OrderCancelledSubscriber` |

O configurador também define tópicos de erro com sufixo `-ERROR` e aplica as políticas de retry/movimentação configuradas no código.

## Organização

Os subscribers estão em `Consumers/Order`. A configuração de conexão, inscrição em tópicos, desserialização e tratamento de erros fica em `Extensions/`. Os tipos de mensagem e as opções compartilhadas ficam no projeto compartilhado `KafkaIntegration`; os subscribers mantêm os tipos de payload necessários ao consumo no próprio projeto.

## Executar localmente

Pré-requisitos e instruções completas para iniciar Kafka e a API estão no [README geral](../../../README.md). Com o broker disponível em `localhost:9092`, execute a partir da raiz:

```powershell
dotnet run --project backend\src\KakfaIntegration.Consumer\KakfaIntegration.Consumer.csproj
```

Inicie o consumidor antes da API produtora para que ele esteja inscrito nos tópicos antes da publicação. As mensagens recebidas aparecem no console.

## Configuração

`appsettings.Development.json` define `Kafka:Connection:BootstrapServers`, `Kafka:Connection:GroupId`, `Kafka:Consumers`, retry e `Telemetry:Endpoint`. A configuração de desenvolvimento usa `localhost:9092`, grupo `consumer` e endpoint OTLP `localhost:4317`.

Use variáveis de ambiente ou User Secrets para credenciais, sem gravá-las em arquivos versionados.

## Dependências

- .NET 10 / `Microsoft.NET.Sdk.Worker`.
- Biblioteca compartilhada `KafkaIntegration`.
- Silverback, Polly, Serilog e OpenTelemetry.
