# Практическая работа №2 — модули и контейнер внедрения зависимостей

Проект выполнен по шаблону `stasnorman/task2_framework` с сохранением идеи каркаса: ядро знает только контракт модуля, загружает модули из каталога `artifacts/modules`, строит порядок запуска по зависимостям и запускает действия модулей через DI-контейнер.

## Что реализовано

- контракт модуля: имя, список зависимостей, версия контракта, регистрация служб и инициализация;
- загрузка модулей из каталога `artifacts/modules`;
- построение корректного порядка запуска по зависимостям;
- понятные ошибки для отсутствующего модуля и циклических зависимостей;
- не менее трёх модулей, реально меняющих поведение программы;
- проверки порядка запуска, отсутствующего модуля, цикла и DI;
- демонстрационные конфигурации для разных сценариев.

## Структура решения

- `src/Pr2.ModulesAndDi.Abstractions` — контракт модулей и общие интерфейсы;
- `src/Pr2.ModulesAndDi.Runtime` — загрузчик модулей, сортировка зависимостей и ошибки;
- `src/Pr2.ModulesAndDi.Host` — консольное приложение-хост;
- `modules-src/*` — отдельные модули как class library;
- `tests/Pr2.ModulesAndDi.Tests` — xUnit-проверки;
- `configs/*.json` — сценарии запуска;
- `artifacts/output` — сюда пишутся текстовый отчёт и JSON-экспорт после запуска.

## Модули

### 1. Catalog.Core
Базовый модуль. Регистрирует хранилище учебных задач в памяти, часы, репозиторий результатов валидации и службы для наблюдения времён жизни объектов.

### 2. Catalog.Logging
Добавляет действие журналирования. Показывает количество задач, текущее время, singleton-id и два разных transient-id, чтобы было видно различие времён жизни.

### 3. Catalog.Validation
Регистрирует три правила проверки данных:
- непустой заголовок;
- непустая тема;
- допустимый диапазон сложности от 1 до 10.

### 4. Catalog.Export
Экспортирует текущие задачи и результаты валидации в JSON-файл `artifacts/output/tasks-export.json`.

### 5. Catalog.Report
Строит текстовый сводный отчёт `artifacts/output/tasks-report.txt`.

### 6–7. Catalog.CycleA / Catalog.CycleB
Служебные модули для демонстрации циклической зависимости.

## Как собрать и протестировать локально

Из корня проекта:

```bash
# 1. восстановить пакеты
dotnet restore tests/Pr2.ModulesAndDi.Tests/Pr2.ModulesAndDi.Tests.csproj

# 2. собрать хост и модули
dotnet build tests/Pr2.ModulesAndDi.Tests/Pr2.ModulesAndDi.Tests.csproj

# 3. запустить тесты
dotnet test tests/Pr2.ModulesAndDi.Tests/Pr2.ModulesAndDi.Tests.csproj

# 4. штатный сценарий
dotnet run --project src/Pr2.ModulesAndDi.Host/Pr2.ModulesAndDi.Host.csproj -- --config configs/default.json
```

После сборки DLL модулей автоматически попадают в каталог `artifacts/modules/*`, откуда их читает хост.

## Демонстрационные сценарии

### Штатный запуск
```bash
dotnet run --project src/Pr2.ModulesAndDi.Host/Pr2.ModulesAndDi.Host.csproj -- --config configs/default.json
```

### Ошибка отсутствующего модуля
```bash
dotnet run --project src/Pr2.ModulesAndDi.Host/Pr2.ModulesAndDi.Host.csproj -- --config configs/missing-module.json
```

### Ошибка циклической зависимости
```bash
dotnet run --project src/Pr2.ModulesAndDi.Host/Pr2.ModulesAndDi.Host.csproj -- --config configs/cycle.json
```

## Архитектурная идея

Ядро приложения не знает предметную область модулей. Оно умеет только:
1. найти DLL модулей;
2. создать экземпляры `IAppModule`;
3. проверить контракт и зависимости;
4. зарегистрировать службы;
5. инициализировать модули;
6. запустить действия `IAppAction`.

Это позволяет добавлять новый модуль без редактирования логики запуска: достаточно положить новую сборку в каталог модулей и добавить имя в конфигурацию.
