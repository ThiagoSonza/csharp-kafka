# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy all project files (csproj, sln, etc.)
COPY ["KakfaIntegration.Consumer/KakfaIntegration.Consumer.csproj", "KakfaIntegration.Consumer/"]
COPY ["KafkaIntegration/KafkaIntegration.csproj", "KafkaIntegration/"]

# Restore dependencies for the Consumer project
RUN dotnet restore "KakfaIntegration.Consumer/KakfaIntegration.Consumer.csproj"

COPY . .
WORKDIR /src/KakfaIntegration.Consumer
RUN dotnet publish "KakfaIntegration.Consumer.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine-extra AS runtime
WORKDIR /app

ENV TZ=America/Sao_Paulo \
    LANG=pt_BR.UTF-8 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=0

# Copy the published output from the build stage
COPY --from=build /app/publish .

USER $APP_UID
ENTRYPOINT ["dotnet", "KakfaIntegration.Consumer.dll"]