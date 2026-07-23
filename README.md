# CurrencyRates.FinanceService

Курсы валют из избранного текущего пользователя. Требует JWT.

## API

| Метод | Путь | Auth | Описание |
|-------|------|------|----------|
| GET | `/api/finance/rates` | JWT | Курсы по favorites |
| POST | `/api/finance/favorites/{currencyId}` | JWT | Добавить в favorites (204, идемпотентно) |
| DELETE | `/api/finance/favorites/{currencyId}` | JWT | Убрать из favorites (204) |
| POST | `/api/finance/dev/token` | нет | JWT для demo (только Development) |
| GET | `/HealthCheck/health` | нет | Health check |

## Demo seed (Development)

При `Seed:Enabled=true` создаётся пользователь:

- name: `demo`
- password: `Demo123!`
- favorites: USD, EUR

В базовом `appsettings.json` seed **выключен**; в Development — включён.

## Проекты

```
src/
  CurrencyRates.FinanceService.Domain/
  CurrencyRates.FinanceService.Application/
  CurrencyRates.FinanceService.Infrastructure/  — EF (без migrations), seed
  CurrencyRates.FinanceService.Api/
tests/
  CurrencyRates.FinanceService.UnitTests/
```

## Быстрый старт

1. MigrationService: накатить схему
2. `dotnet run --project src/CurrencyRates.FinanceService.Api`
3. Рекомендуемый путь: UserService register/login → `POST favorites/USD` → `GET rates`

## .NET

`net8.0` · Clean Architecture · CQRS
