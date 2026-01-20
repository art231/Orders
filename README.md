# Order Tracking Application

Веб-приложение для отслеживания статуса заказов с real-time уведомлениями.

## Архитектура

### Backend
- **Технологии**: .NET 8, ASP.NET Core Web API, Entity Framework Core, PostgreSQL, RabbitMQ, OpenTelemetry
- **Структура**: Clean Architecture (Onion)
  - `Orders.API` - Web API с контроллерами
  - `Orders.Application` - бизнес-логика, сервисы, DTO
  - `Orders.Domain` - сущности, интерфейсы репозиториев
  - `Orders.Infrastructure` - реализация репозиториев, контекст БД, миграции
  - `Orders.MessageBroker` - интеграция с RabbitMQ
  - `Orders.Tests` - unit-тесты

### Frontend
- **Технологии**: React 18, TypeScript, Redux Toolkit, Material-UI, Axios
- **Функциональность**:
  - Список заказов с пагинацией
  - Форма создания нового заказа
  - Детальная страница заказа с отслеживанием статуса
  - Real-time обновления через Server-Sent Events (SSE)

### База данных
- **PostgreSQL** с табличной функцией `GetDailyPayments` для аналитики платежей

### Очередь сообщений
- **RabbitMQ** для асинхронной отправки событий при изменении статуса заказа

## Требования

- Docker и Docker Compose
- .NET 8 SDK (для локальной разработки)
- Node.js 18+ (для локальной разработки)

## Быстрый запуск через Docker Compose

1. Клонируйте репозиторий:
   ```bash
   git clone <repository-url>
   cd Orders
   ```

2. Запустите все сервисы:
   ```bash
   docker-compose up -d
   ```

3. Приложение будет доступно по адресам:
   - Frontend: http://localhost:3000
   - Backend API: http://localhost:5000
   - PostgreSQL: localhost:5432
   - RabbitMQ Management: http://localhost:15672 (guest/guest)

## Локальная разработка

### Backend

1. Перейдите в директорию backend:
   ```bash
   cd backend
   ```

2. Восстановите зависимости:
   ```bash
   dotnet restore
   ```

3. Запустите базу данных и RabbitMQ:
   ```bash
   docker-compose up -d postgres rabbitmq
   ```

4. Примените миграции:
   ```bash
   dotnet ef database update --project Orders.Infrastructure --startup-project Orders.API
   ```

5. Запустите приложение:
   ```bash
   dotnet run --project Orders.API
   ```

### Frontend

1. Перейдите в директорию frontend:
   ```bash
   cd frontend
   ```

2. Установите зависимости:
   ```bash
   npm install
   ```

3. Запустите приложение:
   ```bash
   npm start
   ```

## API Endpoints

### Заказы
- `GET /api/orders` - получить список заказов с пагинацией
- `GET /api/orders/{id}` - получить заказ по ID
- `POST /api/orders` - создать новый заказ
- `PATCH /api/orders/{id}/status` - обновить статус заказа
- `DELETE /api/orders/{id}` - удалить заказ

### Real-time события
- `GET /api/orderevents/{orderId}` - подписаться на события изменения статуса заказа (SSE)

## SQL-функция

В базе данных создана табличная функция для аналитики платежей:

```sql
SELECT * FROM GetDailyPayments(1, '2022-01-02', '2022-01-07');
```

Функция возвращает поденные суммы платежей для указанного клиента и интервала дат. Если за день не было платежей, возвращается 0.

## Тестирование

### Unit-тесты
```bash
cd backend
dotnet test
```

### Интеграционные тесты
```bash
docker-compose -f docker-compose.test.yml up --abort-on-container-exit
```

## Документация

### XML-документация
Backend проект включает XML-документацию для всех публичных классов и методов. Для генерации документации:

```bash
cd backend
dotnet build /p:GenerateDocumentationFile=true
```

### OpenAPI/Swagger
В режиме разработки доступна документация OpenAPI:
- http://localhost:5000/openapi/v1.json
- http://localhost:5000/swagger (если настроен Swagger UI)

## Наблюдаемость

### Логирование
- Логи выводятся в консоль в формате JSON
- Уровни логирования настраиваются через appsettings.json

### OpenTelemetry
- Трассировка запросов через OpenTelemetry
- Метрики производительности
- Экспорт в Jaeger или другие системы мониторинга

## Развертывание

### Production сборка
```bash
# Backend
cd backend
dotnet publish -c Release -o ./publish

# Frontend
cd frontend
npm run build
```

### Docker образы
```bash
# Сборка всех образов
docker-compose build

# Запуск в production режиме
docker-compose -f docker-compose.prod.yml up -d
```

## Лицензия

MIT
