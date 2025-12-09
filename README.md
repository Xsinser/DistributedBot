# DistributedBot

## Цель проекта
Главной целью проекта является реализация системы для обслуживания бота в мессенджере.
К системе применяются следующие требования:
1. Система должна быть реализована на сервисной архитектуре
2. Система должна обладать масштабируюмостью
3. Система должна содержаться в контейнера

К набору технологий системы прилагаются следующие требования:
1. Целевой стек системы - .NET
2. СУБД для хранения основных данных - PostgreSQL
3. СУБД для хранения оперативных данных и кэшей - Redis
4. Брокер сообщений для обмена данными между сервисами - RabbitMQ 

## Описание модулей
1. MessageGetter
2. MessageSender
3. Message RabbitMQ
4. SessionController
5. DomainRabbitMQ
6. PostgreSQL
7. DomainWorker
8. Redis
9. RedisCacheController




docker run --name my-postgres-container -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres