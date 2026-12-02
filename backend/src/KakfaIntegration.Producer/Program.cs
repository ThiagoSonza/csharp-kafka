using KakfaIntegration.Producer.Extensions;

var builder = WebApplication.CreateBuilder(args);
Console.WriteLine($"Current environment: {builder.Environment.EnvironmentName}");

builder.Services.AddHttpContextAccessor();
builder.Services.AddCors();
builder.Services.AddConfigurations(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddTelemetry(builder.Host);
builder.Services.AddKafka();

var app = builder.Build();
app.MapEndpoints();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.Run();