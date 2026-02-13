# Instruções para execução

## Pré-requisitos

- .NET 8 SDK

## Executar a API

```bash
cd src/TestStore.Parfois.Api
dotnet run
```

A API estará disponível em `http://localhost:5000`. A documentação Swagger em `http://localhost:5000/swagger`.

## Endpoints

### Pedido

- **GET** `http://localhost:5000/api/pedido` – Lista todos os pedidos
- **GET** `http://localhost:5000/api/pedido/{id}` – Obtém pedido por código
- **POST** `http://localhost:5000/api/pedido` – Cria pedido; o código do pedido é gerado pela API (body: `{ "itens": [ { "descricao": "...", "precoUnitario": 10, "qtd": 1 } ] }`)
- **PUT** `http://localhost:5000/api/pedido/{id}` – Atualiza pedido (body: `{ "itens": [ ... ] }`; o id vem da rota)
- **DELETE** `http://localhost:5000/api/pedido/{id}` – Remove pedido

### Status

- **POST** `http://localhost:5000/api/status` – Avalia mudança de status (body: `{ "status": "APROVADO", "itensAprovados": 3, "valorAprovado": 20, "pedido": "123456" }`)

## Banco de dados

A aplicação usa Entity Framework Core com banco **InMemory**. Os dados não persistem entre reinícios da aplicação.

## Testes

### Testes unitários

```bash
cd tests/TestStore.Parfois.UnitTests
dotnet test
```

### Testes de integração

```bash
cd tests/TestStore.Parfois.IntegrationTests
dotnet test
```

### Todos os testes

Na raiz da solução:

```bash
dotnet test
```

## Estrutura da solução

- **src/TestStore.Parfois.Api** – API REST (controllers, Program)
- **src/TestStore.Parfois.Application** – Casos de uso, DTOs, interfaces de repositório e serviços
- **src/TestStore.Parfois.Domain** – Entidades, regras de status (AvaliadorDeStatus), constantes
- **src/TestStore.Parfois.Infrastructure** – EF Core, DbContext, repositórios, registro de dependências
- **tests/TestStore.Parfois.UnitTests** – Testes unitários (domínio e aplicação)
- **tests/TestStore.Parfois.IntegrationTests** – Testes de integração (API com InMemory)
