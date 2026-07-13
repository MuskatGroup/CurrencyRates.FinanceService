# CurrencyRates.FinanceService

Курсы валют из избранного текущего пользователя. Требует JWT.

## API

| Метод | Путь | Описание |
|-------|------|----------|
| GET | `/api/finance/rates` | Курсы по favorites пользователя |

## Проекты

```
src/
  FinanceService.Domain/          — Class Library: Currency, Favorite
  FinanceService.Application/     — Class Library: Queries, Handlers (MediatR)
  FinanceService.Infrastructure/  — Class Library: EF, репозитории
  FinanceService.Api/             — ASP.NET Core Web API
tests/
  FinanceService.UnitTests/       — xUnit
```

## NuGet

**Application:** MediatR, FluentValidation  
**Infrastructure:** EF Core + Npgsql  
**Api:** `Microsoft.AspNetCore.Authentication.JwtBearer`  
**Tests:** xUnit, NSubstitute (или Moq)

## .NET

`net8.0` · Clean Architecture · CQRS
