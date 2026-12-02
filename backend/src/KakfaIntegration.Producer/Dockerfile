# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy all project files (csproj, sln, etc.)
COPY ["KakfaIntegration.Producer/KakfaIntegration.Producer.csproj", "KakfaIntegration.Producer/"]
COPY ["KafkaIntegration/KafkaIntegration.csproj", "KafkaIntegration/"]

# Restore dependencies for the Consumer project
RUN dotnet restore "KakfaIntegration.Producer/KakfaIntegration.Producer.csproj"

COPY . .
WORKDIR /src/KakfaIntegration.Producer
RUN dotnet publish "KakfaIntegration.Producer.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine-extra AS runtime
WORKDIR /app

ENV TZ=America/Sao_Paulo \
    LANG=pt_BR.UTF-8 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=0 \
    ASPNETCORE_URLS=http://+:8080

# Copy the published output from the build stage
COPY --from=build /app/publish .

EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "KakfaIntegration.Producer.dll"]