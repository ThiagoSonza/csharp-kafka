# Changelog

Todas as alterações notáveis deste projeto serão documentadas neste arquivo.

## Índice

- [Producer](#producer)
  - [1.0.0](#100---2026-12-02)
- [Consumer](#consumer)
  - [1.0.0](#100---2026-12-02-1)

## Producer

### [1.0.0] - 2026-12-02

- Disponibiliza `POST /create-order` e `DELETE /cancel-order/{orderId}` para publicar eventos de criação e cancelamento nos tópicos Kafka correspondentes.
- Configura os produtores Kafka a partir das definições de tópico e tipo de mensagem, com serialização JSON em camelCase, confirmações `Acks.All` e política de retry.
- Expõe documentação OpenAPI e interface Swagger para os endpoints.
- Configura logging com Serilog e telemetria com OpenTelemetry.
- Inclui Dockerfile multi-stage para .NET 10, com imagem Alpine, execução sem root e porta HTTP 8080.

## Consumer

### [1.0.0] - 2026-12-02

- Consome mensagens dos tópicos `OrderCreated` e `OrderCancelled` e registra os eventos recebidos nos logs.
- Configura os consumidores a partir dos tópicos e tipos de mensagem, com desserialização JSON, grupo de consumo e política de offset.
- Aplica tentativas de retry a `ApplicationException`; mensagens não processadas são encaminhadas para o tópico correspondente com sufixo `-ERROR` e a política pode então ignorá-las.
- Configura logging com Serilog e telemetria com OpenTelemetry.
- Inclui Dockerfile multi-stage para .NET 10, com imagem Alpine e execução sem root.

> Este changelog segue o padrão do [Keep a Changelog](https://keepachangelog.com/pt-BR/1.0.0/) e adere ao [Versionamento Semântico](https://semver.org/lang/pt-BR/).
