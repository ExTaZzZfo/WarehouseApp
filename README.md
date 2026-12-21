# Практическая работа №21 — WarehouseApp

Вариант 1: «Учёт товаров на складе».

## Состав решения
- `WarehouseApp` — WPF-приложение на .NET Framework 4.8.
- `WarehouseApp.Tests` — MSTest.
- SQL Server LocalDB — тестовая БД на локальном компьютере.
- `WarehouseApp/docs` — техническая документация и руководство пользователя.

## Требования
- Windows 10/11
- Visual Studio 2022 с компонентом .NET Framework 4.8 targeting pack и workload .NET desktop development
- SQL Server Express LocalDB
- Git for Windows

## Запуск
1. Открыть `Warehouse19.sln`.
2. В SQL Server Object Explorer подключиться к `(localdb)\\MSSQLLocalDB`.
3. Выполнить `WarehouseApp/Database/InitDatabase.sql`.
4. Проверить локальные строки подключения в `App.config` приложения и тестового проекта.
5. Собрать решение.
6. Запустить тесты через Test > Run All Tests.

Не добавляйте в репозиторий пароли и персональные строки подключения.

## Практическая №21
Изменения выполняются в двух PR:
- PR-1: скидка в зависимости от количества товара (`GetDiscountPercentByQuantity`).
- PR-2: проверка малого остатка (`IsLowStock`).

В PR-1 намеренно присутствует дефект границы `quantity == 10`, который должен быть обнаружен тестом и исправлен отдельным коммитом.
