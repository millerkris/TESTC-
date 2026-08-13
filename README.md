# TestTask

Тестовое задание для стажера C#.  
WebAPI для загрузки и обработки timescale-данных из CSV.



## Стек

- .NET 9
- ASP.NET Core WebAPI
- Entity Framework Core
- PostgreSQL
- Swagger



## Что делает

### 1. Загрузка CSV
`POST /api/Values/upload`

Формат:
Date;ExecutionTime;Value
2024-01-01T10-00-00.0000Z;5.5;10.2

Валидация:
- Дата от 01.01.2000 до текущей
- ExecutionTime >= 0
- Value >= 0
- Строк: 1–10000
- Все поля обязательны

При ошибке — изменения откатываются.

После загрузки считаются и сохраняются:
- Дельта времени (сек)
- Минимальная дата
- Среднее время выполнения
- Среднее значение
- Медиана
- Максимум
- Минимум

Если файл с таким именем уже есть — старые данные удаляются, новые записываются.



### 2. Получение результатов
`GET /api/Results`

Фильтры (все необязательные):
- FileName (частичное совпадение)
- MinDateFrom / MinDateTo
- AvgValueFrom / AvgValueTo
- AvgExecTimeFrom / AvgExecTimeTo



### 3. Последние 10 значений
`GET /api/Values/last/{fileName}`

Возвращает 10 последних записей по дате для указанного файла.


## Запуск

1. Поставить PostgreSQL, создать базу `TestTaskDb`

2. В `appsettings.json` указать пароль:
```json
"DefaultConnection": "Host=localhost;Database=TestTaskDb;Username=postgres;Password=твой_пароль"
Применить миграции:

bash
cd TestTask.Api
dotnet ef database update --context AppDbContext --project ../TestTask.Infrastructure/TestTask.Infrastructure.csproj
Запустить:

bash
dotnet run
Swagger: http://localhost:5253/swagger

Структура

TestTask.Api/          — контроллеры, middleware
TestTask.Application/  — сервисы, DTO, валидация
TestTask.Domain/       — сущности
TestTask.Infrastructure/ — DbContext, миграции
Пример CSV
csv
2024-01-01T10-00-00.0000Z;5.5;10.2
2024-01-01T10-01-00.0000Z;3.2;15.7
2024-01-01T10-02-00.0000Z;2.1;8.9



## ✅ Команды для Git

```bash
git add README.md
git commit -m "Update README"
git push