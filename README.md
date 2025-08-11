# Store API 🛒

API REST desenvolvida em **ASP.NET Core 8** e **Entity Framework Core** para gerenciamento de produtos e pedidos.

## Funcionalidades
- CRUD de produtos (com validação e tratamento de erros)
- Cadastro de pedidos (em breve)
- Documentação interativa com Swagger

## Tecnologias
- ASP.NET Core 8
- Entity Framework Core (SQLite)
- Swagger (Swashbuckle)
- Injeção de Dependência

## Como executar
```bash
git clone https://github.com/juanmp8/store-api.git
cd store-api/Store.Api
dotnet restore
dotnet ef database update
dotnet run