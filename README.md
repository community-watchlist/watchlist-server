# Community Watchlist API
REST API для ведення персональних списків перегляду фільмів, серіалів та аніме. 

Стек: ASP.NET Core (. NET 10.0), PostgreSQL, EF Core, автентифікація Clerk. 

Дані про тайтли підтягуються з TMDB та Jikan, кешуються й періодично оновлюються.

## Обрана тема
**Watchlist** — сервіс, у якому користувач веде список фільмів, серіалів та аніме,
які дивиться, дивився або планує подивитися. Умовно він поділяється на дві частини:

- **Каталог** — спільна база тайтлів (з описом, жанрами, постерами, епізодами).
  Дані беруться із зовнішніх API (TMDB, Jikan), тож вручну їх вносити не потрібно.
- **Вотчліст** — особистий список користувача. До нього додаються тайтли зі статусом
  (дивлюсь, заплановано, завершено), прогресом («15 із 20 серій»), оцінкою та нотатками.
  Список може бути публічним або приватним.


## Зіставлення ролей із сутностями
| Роль | Сутності |
|---|---|
| **Main** | `Titles` |
| **Group** | `Watchlist`, `Genre` |
| **Link** | `WatchlistItem`, `TitleGenre`, `UserScoreTitles`, `UserScoreEpisodes` |
| **Attachment** | `TitlePosters` |
| **Attributes** | `WatchlistItemAttributes`, `UserAttributes`, `TitleAttributes`, `EpisodeAttributes` |

## Локальний запуск API

### Передумови

Перед запуском переконайтеся, що встановлено:

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) 
- [Docker](https://www.docker.com/)

### Інструкція запуску

1. Клонувати репозиторій і перейти до його кореневої директорії.

2. Запустити PostgreSQL за допомогою Docker:

   ```bash
   docker run --name watchlist-db \
     -e POSTGRES_PASSWORD=postgres \
     -e POSTGRES_DB=watchlist \
     -p 5432:5432 \
     -d postgres:16
   ```

3. Налаштувати конфігурацію застосунку.

   Для локального запуску необхідно вказати такі параметри через .NET User Secrets:

   | Параметр | Опис |
   |---|---|
   | `ConnectionStrings__DefaultConnection` | Рядок підключення до PostgreSQL |
   | `Integrations__TmdbApi__AccessToken` | TMDB API Access Token |
   | `Clerk__Authority` | Clerk issuer URL |
   | `Clerk__SecretKey` | Clerk Secret Key |
   | `Clerk__Audience` | Очікувана аудиторія JWT |
   | `Clerk__AuthorizedParties__0` | Дозволений origin клієнтського застосунку |

   Приклад налаштування через змінні середовища:

   ```bash
   export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=watchlist;Username=postgres;Password=postgres"
   export Integrations__TmdbApi__AccessToken="<ваш TMDB access token>"
   export Clerk__Authority="<ваш Clerk authority>"
   export Clerk__SecretKey="<ваш Clerk secret key>"
   export Clerk__Audience="<ваша Clerk audience>"
   export Clerk__AuthorizedParties__0="http://localhost:5173"
   ```

   Усі значення, крім `Clerk__AuthorizedParties__0`, потрібно отримати з відповідних сервісів або конфігурації проєкту. Не додавайте реальні секрети до репозиторію.

4. Застосувати міграції бази даних:

   ```bash
    dotnet ef database update --project src/Infrastructure/Infrastructure.csproj --startup-project src/Api/Api.csproj
   ```

5. Запустити API:

   ```bash
   dotnet run --project src/Api/Api.csproj
   ```

   Після успішного запуску API буде доступне за адресою, зазначеною в консолі.

## Запуск тестів

Для запуску всіх тестів із кореневої директорії репозиторію:

```bash
dotnet test
```
