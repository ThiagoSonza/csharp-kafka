# KakfaIntegration.Producer

API ASP.NET Core responsável por receber comandos HTTP de pedidos, criar as mensagens de domínio correspondentes e publicá-las no Apache Kafka por meio do Silverback.

## Fluxos disponíveis

| Operação        | Método e rota                    | Tópico           |
| --------------- | -------------------------------- | ---------------- |
| Criar pedido    | `POST /create-order`             | `OrderCreated`   |
| Cancelar pedido | `DELETE /cancel-order/{orderId}` | `OrderCancelled` |

## Organização

Os endpoints ficam nas fatias de domínio em `KafkaIntegration/Domain/Orders/Features`. Este executável mapeia implementações de `IEndPoint` encontradas na biblioteca comum e concentra a inicialização HTTP, Kafka e telemetria em `Program.cs` e `Extensions/`.

## Executar localmente

Pré-requisitos, inicialização do broker, exemplo de chamadas HTTP e detalhes da arquitetura estão no [README geral](../../../README.md). Resumidamente, com Kafka em `localhost:9092`, execute a partir da raiz:

```powershell
dotnet run --project backend\src\KakfaIntegration.Producer\KakfaIntegration.Producer.csproj
```

O perfil HTTP local publica a API em `http://localhost:5055`; a documentação Swagger fica em `http://localhost:5055/swagger`.

## Configuração

`appsettings.Development.json` define `Kafka:Connection:BootstrapServers`, `Kafka:Producers` (tipo de mensagem e tópico), retry e `Telemetry:Endpoint`. A configuração de desenvolvimento aponta para `localhost:9092` e `localhost:4317`.

## Dependências

- .NET 10 / `Microsoft.NET.Sdk.Web`.
- Projeto compartilhado `KafkaIntegration`.
- Silverback, Swagger/OpenAPI, Serilog e OpenTelemetry.
