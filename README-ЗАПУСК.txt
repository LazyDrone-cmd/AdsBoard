ADSBOARD — ІНСТРУКЦІЯ ЗАПУСКУ (Windows + Visual Studio)

ВАЖЛИВО:
Проєкт підготовлений під .NET 8 та SQL Server LocalDB. Для запуску потрібна Visual Studio 2022
із компонентом "ASP.NET and web development" та SQL Server Express LocalDB.

1. Розпакуйте AdsBoard.zip у звичайну папку, наприклад C:\Projects\AdsBoard.
2. Відкрийте файл AdsBoard.csproj у Visual Studio 2022.
3. Якщо Visual Studio запропонує відновити NuGet-пакети — погодьтеся.
   Або відкрийте Tools -> NuGet Package Manager -> Package Manager Console
   та виконайте: dotnet restore
4. Відкрийте Package Manager Console (Tools -> NuGet Package Manager -> Package Manager Console).
5. Переконайтеся, що Default project — AdsBoard.
6. Виконайте команди по черзі:

   Add-Migration InitialAdsBoard
   Update-Database

   Перша команда створить міграцію, друга створить базу AdsBoardDb у LocalDB.
   Якщо команда Add-Migration не розпізнається, виконайте:
   dotnet tool install --global dotnet-ef --version 8.0.11
   та перезапустіть Visual Studio. Також перевірте, що пакет
   Microsoft.EntityFrameworkCore.Tools встановлений (він уже вказаний у csproj).

7. У Visual Studio натисніть зелений трикутник (https) або F5.
8. Відкриється сайт AdsBoard у браузері.

ЯК ЗНАЙТИ БАЗУ:
SQL Server Object Explorer -> (localdb)\MSSQLLocalDB -> Databases -> AdsBoardDb.
Таблиці Categories, Advertisements та таблиці AspNet... належать Identity.


ЯКЩО НЕ ЗАПУСКАЄТЬСЯ:
- Перевірте, що встановлений .NET 8 SDK.
- Перевірте, що SQL Server Express LocalDB встановлений.
- Перевірте рядок підключення в appsettings.json.
- Якщо порт HTTPS зайнятий, запустіть профіль http або змініть порт у властивостях запуску.
