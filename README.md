# ✅ Todo App

Aplicação fullstack de lista de tarefas com funcionalidades de adicionar, editar e concluir tarefas.

## 🛠️ Tecnologias e Versões

| Camada   | Tecnologia              | Versão |
| -------- | ----------------------- | ------ |
| Frontend | Vue.js                  | 3.5    |
| Frontend | TypeScript              | 5.9    |
| Frontend | Vite                    | 8.0    |
| Backend  | ASP.NET Core Web API    | 8.0    |
| Backend  | Entity Framework Core   | 8.0.4  |
| Banco    | SQL Server              | 2022   |
| Infra    | Docker / Docker Compose | -      |

---

## 🚀 Como rodar o projeto (com Docker)

### Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/) instalado
- [Docker Compose](https://docs.docker.com/compose/install/) instalado

### Executar

```bash
docker compose up --build
```

Aguarde todos os containers subirem (API, Frontend e Banco de Dados).

### Acessar

| Serviço           | URL                           |
| ----------------- | ----------------------------- |
| Frontend          | http://localhost:3000         |
| Backend (Swagger) | http://localhost:5010/swagger |

### Parar

```bash
docker compose down
```

---

## 💻 Como rodar localmente (sem Docker)

### Pré-requisitos

- [Node.js](https://nodejs.org/) >= 20
- [.NET SDK](https://dotnet.microsoft.com/download) 8.0
- [SQL Server](https://www.microsoft.com/sql-server) 2022 (ou compatível)

### 1. Banco de Dados

Certifique-se de que o SQL Server está rodando e acessível. Ajuste a connection string em `backend/TodoApp.Api/appsettings.json` se necessário:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Database=TodoDb;User Id=sa;Password=<sua_senha>;TrustServerCertificate=True;"
  }
}
```

### 2. Backend

```bash
cd backend/TodoApp.Api
dotnet restore
dotnet run
```

A API estará disponível em `http://localhost:5010` com Swagger em `/swagger`.

### 3. Frontend

```bash
cd frontend
npm install
npm run dev
```

O frontend estará disponível em `http://localhost:5173`.

> **Nota:** ao rodar localmente, o frontend faz chamadas para `/api` via proxy. Verifique o `vite.config.ts` para ajustar o endereço do backend se necessário.

---

## 📁 Estrutura do Projeto

```
todo-app/
├── backend/
│   ├── TodoApp.Api/
│   │   ├── Controllers/     # Endpoints da API
│   │   ├── Data/            # DbContext (Entity Framework)
│   │   ├── DTOs/            # Data Transfer Objects
│   │   ├── Migrations/      # Migrations do EF Core
│   │   ├── Models/          # Entidades
│   │   └── Program.cs       # Entry point da API
│   └── Dockerfile
├── frontend/
│   ├── src/
│   │   ├── components/      # Componentes Vue (TaskForm, TaskList)
│   │   ├── services/        # Configuração do Axios
│   │   ├── types/           # Interfaces TypeScript
│   │   ├── App.vue          # Componente raiz
│   │   └── main.ts          # Entry point do frontend
│   └── Dockerfile
├── docker-compose.yml
└── README.md
```

---

## 📝 Funcionalidades

- **Adicionar** tarefas
- **Editar** descrição de tarefas pendentes
- **Concluir** tarefas (checkbox)
- **Filtrar** por: Todos / Pendentes / Concluídas

---

## 🔌 Endpoints da API

| Método | Rota                       | Descrição                 |
| ------ | -------------------------- | ------------------------- |
| GET    | `/api/tasks`               | Listar todas as tarefas   |
| GET    | `/api/tasks/pending`       | Listar tarefas pendentes  |
| GET    | `/api/tasks/completed`     | Listar tarefas concluídas |
| POST   | `/api/tasks`               | Criar nova tarefa         |
| PUT    | `/api/tasks/{id}`          | Editar descrição          |
| PATCH  | `/api/tasks/{id}/complete` | Concluir tarefa           |
