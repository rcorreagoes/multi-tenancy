# Multi-tenancy por schema (.NET 11 + PostgreSQL)

Projeto de estudo: login global e um schema por empresa.

```
banco multitenancy
├── public             empresa, usuario
├── empresa_<id A>     produto
└── empresa_<id B>     produto
```

## Rodar

```bash
docker compose up -d --wait
dotnet run --project src/MultiTenancy.Api
```

Scalar: http://localhost:5080/scalar. Faça login, copie o `token` e cole em *Authentication*. Há um roteiro pronto em `requests.http`.

Testes (exigem Docker; usam um Postgres descartável): `dotnet test`

## URLs

| URL | Login | O que faz |
|---|---|---|
| `POST /empresas` | não | cria a empresa, o schema e a tabela `produto` |
| `GET /empresas` | não | lista empresas |
| `POST /usuarios` | não | cadastra usuário em uma empresa |
| `GET /usuarios?nome=&email=&empresaId=` | sim | filtra usuários de todas as empresas |
| `POST /auth/login` | não | devolve o JWT |
| `GET /produtos`, `GET /produtos/{id}` | sim | lê produtos da empresa logada |
| `POST /produtos`, `PUT` e `DELETE /produtos/{id}` | sim | altera produtos da empresa logada |

## Como o tenant é escolhido

1. O login grava `empresa_id` no JWT (`Infrastructure/Seguranca/Jwt.cs`).
2. A cada requisição, `Api/TenantDoToken.cs` lê essa claim e obtém o `SchemaTenant`.
3. `TenantDbContext.Configurar` abre a conexão com `search_path` igual a esse schema.
4. O EF executa `SELECT ... FROM produto`, e o Postgres resolve a tabela no schema certo.

## Camadas

- **Domain**: entidades, objetos de valor (`Email`, `SchemaTenant`), regras e interfaces de repositório.
- **Application**: casos de uso e portas (`ITenantAtual`, `IProvisionadorTenant`...).
- **Infrastructure**: `GlobalDbContext`, `TenantDbContext`, repositórios, JWT e hash de senha.
- **Api**: endpoints e tratamento de erros.

## Migrations

Ao subir, a API migra a base global e depois o schema de cada empresa. Para criar uma nova:

```bash
dotnet tool restore
P=src/MultiTenancy.Infrastructure
dotnet ef migrations add NomeDaMudanca -p $P -s $P -c TenantDbContext -o Tenant/Migrations
dotnet ef migrations add NomeDaMudanca -p $P -s $P -c GlobalDbContext -o Global/Migrations
```

## Limites (é um estudo)

- Os cadastros são abertos e o filtro de usuários atravessa empresas; em produção, restrinja os dois.
- Cada empresa usa seu próprio pool de conexões: com centenas delas, ajuste os limites ou use um PgBouncer.
- Migrar todos os tenants na subida fica lento com muitas empresas.
- A chave JWT de `appsettings.Development.json` serve só para desenvolvimento.
