# Nutryon - Sprint 4 (.NET)

## Integrantes
| Nome   | RM     |
|--------|--------|
| Lucas  | 561120 |
| Luann  | 560313 |
| Renato | 560928 |
| Victor | 560087 |

---

## Visão Geral

O **Nutryon** é uma API REST desenvolvida em **ASP.NET Core 9** para gerenciamento de usuários e refeições nutricionais. Esta é a **entrega final (Sprint 4)**, que consolida todas as funcionalidades das sprints anteriores e adiciona os requisitos finais da disciplina *Advanced Business Development with .NET*:

- API RESTful completa, com **Swagger**, **paginação**, **ordenação**, **filtros** e **HATEOAS**;
- **Autenticação e autorização com JWT**;
- Persistência **relacional (Oracle)** e **NoSQL (MongoDB)**;
- **Monitoramento, observabilidade e testes automatizados** (Health Checks, Serilog, OpenTelemetry, xUnit);
- Documentação final com diagrama de arquitetura.

---

## Arquitetura

A solução segue os princípios de **Clean Architecture**, com separação clara de responsabilidades em camadas. A camada de Domínio é o núcleo e não depende de nenhuma outra; as dependências apontam sempre para dentro.

![Arquitetura da solução](docs/arquitetura.png)

```
Nutryon/
├── src/
│   ├── Nutryon.Domain/           # Entidades e interfaces (abstrações dos repositórios)
│   ├── Nutryon.Application/      # Casos de uso, DTOs e validações (FluentValidation)
│   ├── Nutryon.Infrastructure/   # EF Core (Oracle), MongoDB, repositórios e migrations
│   ├── Nutryon.Api/              # Controllers, middlewares, JWT, health checks, Swagger
│   └── Nutryon.Web/              # Camada de visualização (MVC)
├── tests/
│   ├── Nutryon.UnitTests/        # Testes unitários (xUnit + Moq) — padrão AAA
│   └── Nutryon.IntegrationTests/ # Testes de integração (WebApplicationFactory)
├── docs/
│   └── arquitetura.png           # Diagrama da arquitetura
└── Nutryon.sln
```

**Fluxo de dependências:** `Api → Application → Domain` e `Infrastructure → Domain`. As regras de negócio ficam isoladas de detalhes de infraestrutura (banco, frameworks).

---

## Pré-requisitos

- .NET SDK 9.0
- Docker (para o MongoDB)
- Acesso ao banco Oracle configurado em `src/Nutryon.Api/appsettings.json`

---

## Como rodar o projeto

1. **Suba o MongoDB com Docker:**
```
docker run -d --name nutryon-mongo -p 27017:27017 mongo:7
```

2. **Execute a API:**
```
dotnet run --project src/Nutryon.Api
```

3. **Acesse o Swagger no navegador:**
```
https://localhost:7246/swagger
```

A string de conexão com o Oracle é configurada em `src/Nutryon.Api/appsettings.json`. As configurações do MongoDB e do JWT também ficam nesse arquivo (seções `Mongo` e `Jwt`).

---

## Autenticação (JWT)

A API protege endpoints sensíveis com **JSON Web Tokens**.

1. Faça login em `POST /api/auth/login` com um dos perfis de demonstração:

| Usuário | Senha    | Perfil |
|---------|----------|--------|
| admin   | admin123 | Admin  |
| user    | user123  | User   |

2. O endpoint retorna um `token`.
3. No Swagger, clique em **Authorize** (cadeado), cole o token e confirme.
4. Acesse o endpoint protegido `GET /api/perfil` — sem token retorna **401**, com token válido retorna **200**.

---

## Endpoints da API

**Autenticação**
- `POST /api/auth/login` — gera um token JWT

**Perfil (protegido por JWT)**
- `GET /api/perfil` — retorna dados do usuário autenticado

**Usuários** (com paginação, ordenação, filtro e HATEOAS)
- `GET /api/usuarios?page=1&pageSize=10&sort=asc&nome=` — lista paginada com links HATEOAS
- `POST /api/usuarios` — cria um novo usuário
- `PUT /api/usuarios/{id}` — atualiza um usuário existente
- `DELETE /api/usuarios/{id}` — remove um usuário

**Refeições**
- `POST /api/usuarios/{idUsuario}/refeicoes` — registra uma refeição com itens (também grava log no MongoDB)
- `GET /api/usuarios/{idUsuario}/refeicoes?data=YYYY-MM-DD` — lista refeições por data

**Log de Refeições (MongoDB / NoSQL)**
- `GET /api/refeicoes-log` — lista os documentos de log gravados no MongoDB
- `POST /api/refeicoes-log` — registra um documento de log no MongoDB

**Diagnóstico (protegido por API Key)**
- `GET /api/diagnostics/secure` — requer header `X-API-KEY`

---

## Persistência de Dados

**Oracle (relacional)** — usuários, refeições e itens são persistidos via **Entity Framework Core** com o padrão **Repository**, em tabelas mapeadas (`USUARIO`, `REFEICAO`, etc).

**MongoDB (NoSQL)** — cada refeição criada gera um documento de log/auditoria na coleção `refeicao_logs`, demonstrando a integração NoSQL através do `MongoDB.Driver` e de um repositório dedicado (`RefeicaoLogRepository`).

---

## Monitoramento e Observabilidade

**Health Checks**
- `GET /health/live` — liveness (a aplicação está no ar)
- `GET /health/ready` — readiness (checa Oracle e serviços externos); retorna 503 se algo falhar

**Logging Estruturado (Serilog)** — logs no console e em arquivo (`logs/nutryon-YYYYMMDD.log`), cada requisição com um `CorrelationId` para rastreamento.

**Tracing e Métricas (OpenTelemetry)** — traces de requisições HTTP, chamadas externas e queries de banco, além de métricas de desempenho e do runtime .NET.

---

## Como testar

Rodar todos os testes (unitários + integração):
```
dotnet test
```

Resultado esperado:
```
Resumo do teste: total: 15; falhou: 0; bem-sucedido: 15; ignorado: 0
```

Os testes unitários seguem o padrão **AAA (Arrange, Act, Assert)** com Moq para mocking. Os testes de integração usam `WebApplicationFactory<Program>` com banco InMemory e validam o fluxo HTTP completo.

---

## Tecnologias Utilizadas

- ASP.NET Core 9 / .NET 9
- Entity Framework Core (Oracle)
- MongoDB.Driver (NoSQL)
- Autenticação JWT (Microsoft.AspNetCore.Authentication.JwtBearer)
- FluentValidation
- Serilog (logging estruturado)
- OpenTelemetry (tracing e métricas)
- Swagger / OpenAPI (Swashbuckle)
- xUnit + Moq (testes)

