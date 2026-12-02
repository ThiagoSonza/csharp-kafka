# KafkaIntegration

Biblioteca .NET compartilhada pelos projetos `KakfaIntegration.Producer` e `KakfaIntegration.Consumer`. Ela reúne contratos de mensagens, funcionalidades de domínio e tipos de configuração usados pelos dois processos.

## Responsabilidades

- Definir o request e as mensagens relacionadas a pedidos.
- Agrupar os endpoints do domínio por feature/Vertical Slice.
- Compartilhar opções de configuração do Kafka e da telemetria.

## Estrutura

```text
Domain/
  Orders/
    Features/
      CreateOrder/
        CreateOrderEndpoint.cs
        CreateOrderRequest.cs
        OrderCreatedMessage.cs
      CancelOrder/
        CancelOrderEndpoint.cs
        OrderCancelledMessage.cs
    Shared/
Shared/
  Kakfa/
  Telemetry/
```

`CreateOrderEndpoint` e `CancelOrderEndpoint` implementam `IEndPoint`; o Producer descobre e mapeia essas implementações em tempo de inicialização. As mensagens `OrderCreatedMessage` e `OrderCancelledMessage` são publicadas nos tópicos de mesmo nome, configurados nos executáveis.

## Uso e dependências

Este projeto é uma biblioteca, não um processo executável. É compilado como dependência transitiva da solution e não possui comando `dotnet run` próprio.

```powershell
dotnet build backend\src\KafkaIntegration\KafkaIntegration.csproj
```

O projeto usa .NET 10, referencia `Microsoft.AspNetCore.App` e depende de `Silverback.Integration.Kafka`. Os projetos consumidores desta biblioteca são listados no [README geral](../../../README.md).

## Adição de features

Organize cada nova capacidade de domínio em uma pasta própria sob `Domain/<Contexto>/Features/<Feature>`, mantendo request, mensagem e endpoint relacionados juntos. Atualize os mapeamentos e as configurações de publicação/consumo nos projetos executáveis quando a feature introduzir novas mensagens ou tópicos.
