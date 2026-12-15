# OrderApp — ASP.NET Core MVC + Amazon SQS + AWS Lambda + CloudWatch

Застосунок для оформлення замовлень. Форма MVC формує замовлення, серіалізує його в JSON і відправляє в Amazon SQS. Черга автоматично запускає AWS Lambda, яка розраховує вартість замовлення та пише результат у CloudWatch Logs.

## Архітектура

```
ASP.NET Core MVC  →  Amazon SQS (orders-queue)  →  AWS Lambda (OrderProcessor)  →  CloudWatch Logs
```

## Структура репозиторію

| Шлях | Опис |
|---|---|
| `Controllers/OrderController.cs` | Форма замовлення, відправка в SQS |
| `Models/OrderViewModel.cs` | Модель форми з валідацією |
| `Models/OrderMessage.cs` | Модель повідомлення (JSON) |
| `Services/OrderQueueService.cs` | Відправка JSON у SQS через AWS SDK |
| `Views/Order/` | Сторінки форми та успішного прийняття замовлення |
| `OrderProcessor/Function.cs` | Lambda: отримання повідомлень, десеріалізація, логування |
| `OrderProcessor/Services/OrderCalculator.cs` | Логіка розрахунків |

## Правила розрахунку

**Знижка** (застосовується одна, найбільша):

| Умова | Знижка |
|---|---|
| Кількість ≥ 10 | 15% |
| Сума ≥ 20 000 грн | 10% |
| Кількість ≥ 5 або сума ≥ 5 000 грн | 5% |
| Інакше | 0% |

**Доставка** (від суми після знижки):

| Тип | Вартість |
|---|---|
| Самовивіз | 0 грн |
| Стандартна | 100 грн, безкоштовно від 3 000 грн |
| Експрес | 250 грн, від 10 000 грн — 125 грн |

**Фінальна сума** = сума товарів − знижка + доставка.

## Результати тестування (CloudWatch Logs)

| Клієнт | Товар | Ціна × К-сть | Доставка | Початкова сума | Знижка | Доставка | Фінал |
|---|---|---|---|---|---|---|---|
| Іван Петренко | Ноутбук | 25000 × 2 | Express | 50000.00 | 10% (−5000.00) | 125.00 | 45125.00 |
| Олена Коваль | Мишка | 500 × 3 | Standard | 1500.00 | 0% | 100.00 | 1600.00 |
| Петро Шевчук | Ручка | 20 × 12 | Pickup | 240.00 | 15% (−36.00) | 0.00 | 204.00 |
| Марія Бойко | Навушники | 1200 × 5 | Standard | 6000.00 | 5% (−300.00) | 0.00 | 5700.00 |

## Налаштування AWS (регіон eu-north-1)

- **SQS:** Standard queue `orders-queue`, Visibility timeout 60 с.
- **IAM user** `orderapp-sqs-sender` (для MVC): лише `sqs:SendMessage`, `sqs:GetQueueUrl`, `sqs:GetQueueAttributes` на цю чергу.
- **IAM role** `OrderProcessorLambdaRole` (для Lambda): політика `AWSLambdaSQSQueueExecutionRole` (читання SQS + запис у CloudWatch Logs).
- **Lambda** `OrderProcessor`: runtime .NET 10, x86_64, handler `OrderProcessor::OrderProcessor.Function::FunctionHandler`, trigger — SQS `orders-queue`.

## Секрети

Ключі AWS у репозиторії **не зберігаються**. MVC отримує їх зі змінних середовища, які автоматично читає AWS SDK:

```
AWS_ACCESS_KEY_ID
AWS_SECRET_ACCESS_KEY
```

У `appsettings.json` лише регіон та URL черги.

## Запуск

```bash
export AWS_ACCESS_KEY_ID=...
export AWS_SECRET_ACCESS_KEY=...
dotnet run --no-launch-profile --urls http://0.0.0.0:5000
```

## Збірка Lambda

```bash
cd OrderProcessor
dotnet lambda package -c Release -f net10.0 -o order-processor.zip
```

Архів завантажується в консолі AWS: **Lambda → Code → Upload from → .zip file**.

## Посилання

- Опублікований застосунок: https://orderapp-bidzo22-b7dzcahjd7cqh4ah.swedencentral-01.azurewebsites.net