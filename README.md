# Corporate Portal Starter

Минимальный шаблон корпоративного портала с единой аутентификацией и микросервисной архитектурой.

## Стек
- **Auth**: Duende IdentityServer + ASP.NET Identity + PostgreSQL
- **API**: ASP.NET Core 8 (Testing Service)
- **Gateway**: YARP Reverse Proxy
- **Frontend**: React + Vite + oidc-client-ts
- **Оркестрация**: Docker Compose

## Запуск

### 1. Убедись, что Docker Desktop запущен

### 2. Запустить бэкенд
```bash
docker-compose up -d
```

> При первом запуске подожди 10–15 сек, пока прогрузятся миграции.

### 3. Запустить фронтенд
```bash
cd frontend
npm install
npm run dev
```

### 4. Открыть
http://localhost:3000

Первый вход:
1. Нажми **Login**
2. Перейди по ссылке **Register** и создай аккаунт
3. Войди — и получи доступ к сервисам