using KakfaIntegration.Consumer.Extensions;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddOptions();
builder.Services.AddKafka();
builder.Services.AddHttpContextAccessor();
builder.Services.AddConfigurations(builder.Configuration);
builder.AddTelemetry();

var host = builder.Build();
await host.RunAsync();