# AuthApi em C#

Português
----------

Projeto simples de autenticação para estudos e experimentos.

- **Stack:** .NET 8/10 (ASP.NET Core), Entity Framework Core, MySQL
- **Finalidade:** API de exemplo com cadastro, login JWT e operações básicas de usuário.

Run / Execução

- Restaurar/Build/Run:

```bash
dotnet restore
dotnet build
dotnet run
```

Endpoints principais

- `POST /api/Auth/login` — Faz login e retorna token JWT.
- `POST /api/user` — Cria usuário (aberto, sem autenticação).
- `GET /api/user` — Lista usuários (Bearer token requerido).
- `GET /api/user/{userId}` — Retorna usuário por id (Bearer token requerido).
- `PUT /api/user/{userId}` — Atualiza usuário (Bearer token requerido).
- `DELETE /api/user/{userId}` — Deleta usuário (Bearer token requerido).
- `GET /api/user/me` — Retorna perfil do usuário autenticado (Bearer token requerido).

Observações de segurança

- Atualmente qualquer usuário autenticado pode ler/editar/deletar qualquer outro usuário. na proxima att farei com que o `userId` da rota corresponde ao `sub` do token, ou aplique permissões/roles.
- O token JWT e algumas credenciais estão hardcoded, na proxima Att irei padronizar isso (o objetivo do projeto é apenas para fins educacionais).

Licença

- Projeto para fins educacionais.

English
-------

Lightweight authentication example API for learning and experiments.

- **Stack:** .NET 8/10 (ASP.NET Core), EF Core, MySQL
- **Purpose:** Example API with user registration, JWT login and basic user operations.

Quick setup

- Use `appsettings.json` or environment variables for connection strings and secrets.
- Do not commit secrets (JWT secret, passwords). Use environment vars or a local `.env` file excluded from Git.

Example (appsettings.json):

```json
"Jwt": { "Secret": "<your-secret-here>" }
```

Or environment var:

```env
JWT_SECRET=yoursecret
```

Run

```bash
dotnet restore
dotnet build
dotnet run
```

Main endpoints

- `POST /api/Auth/login` — Login, returns JWT.
- `POST /api/user` — Create user (no auth required).
- `GET /api/user` — List users (requires Bearer token).
- `GET /api/user/{userId}` — Get user by id (requires Bearer token).
- `PUT /api/user/{userId}` — Update user (requires Bearer token).
- `DELETE /api/user/{userId}` — Delete user (requires Bearer token).
- `GET /api/user/me` — Get authenticated user profile (requires Bearer token).
- keep it secret.

This project is intended for study and experimentation only.
