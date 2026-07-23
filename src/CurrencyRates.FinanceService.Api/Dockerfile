# См. статью по ссылке https://aka.ms/customizecontainer, чтобы узнать как настроить контейнер отладки и как Visual Studio использует этот Dockerfile для создания образов для ускорения отладки.

# Этот этап используется при запуске из VS в быстром режиме (по умолчанию для конфигурации отладки)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Этот этап используется для сборки проекта службы
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/CurrencyRates.FinanceService.Api/CurrencyRates.FinanceService.Api.csproj", "src/CurrencyRates.FinanceService.Api/"]
COPY ["src/CurrencyRates.FinanceService.Application/CurrencyRates.FinanceService.Application.csproj", "src/CurrencyRates.FinanceService.Application/"]
COPY ["src/CurrencyRates.FinanceService.Domain/CurrencyRates.FinanceService.Domain.csproj", "src/CurrencyRates.FinanceService.Domain/"]
COPY ["src/CurrencyRates.FinanceService.Infrastructure/CurrencyRates.FinanceService.Infrastructure.csproj", "src/CurrencyRates.FinanceService.Infrastructure/"]
RUN dotnet restore "./src/CurrencyRates.FinanceService.Api/CurrencyRates.FinanceService.Api.csproj"
COPY . .
WORKDIR "/src/src/CurrencyRates.FinanceService.Api"
RUN dotnet build "./CurrencyRates.FinanceService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Этот этап используется для публикации проекта службы, который будет скопирован на последний этап
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CurrencyRates.FinanceService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Этот этап используется в рабочей среде или при запуске из VS в обычном режиме (по умолчанию, когда конфигурация отладки не используется)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CurrencyRates.FinanceService.Api.dll"]
