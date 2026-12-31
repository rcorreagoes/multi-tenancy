# Multi-tenancy por schema: plano de implementação

**Spec:** `docs/superpowers/specs/2026-12-31-multi-tenancy-design.md`
**Execução:** direta, na mesma sessão.
**Stack:** .NET 11, EF Core 11 + Npgsql, JWT, Swashbuckle, xUnit v3, Testcontainers.

## Decisões
- Schema = `empresa_{guid sem hífens}`, derivado do id da empresa. O token leva só `empresa_id`.
- `search_path` contém apenas o schema do tenant (sem `public`): falha em vez de cair em outro schema.
- Histórico de migrations dentro de cada schema. Na subida, a API migra o global e todos os tenants.
- Criar empresa: insert + provisionamento do schema dentro da transação global; se falhar, a empresa não é gravada.
- `produto.id` é inteiro sequencial: o id 1 existe em cada empresa, o que evidencia o isolamento.
- Erros em ProblemDetails: 400 validação, 401 login, 404 não encontrado, 409 duplicado.

## Tarefas
- [x] 1. Solution, projetos, compose do Postgres (5433)
- [x] 2. Domain + testes de unidade
- [x] 3. Application (casos de uso e portas)
- [x] 4. Infrastructure (contextos, repositórios, migrations, JWT, hash)
- [x] 5. Api (endpoints, Swagger, tenant pelo token, erros)
- [x] 6. Testes de integração com Postgres real
- [x] 7. README, arquivo `.http` e verificação com a API rodando

## Casos de atenção (cada um com teste)
1. Empresa B tenta ler/alterar/excluir produto por id que só existe na A → 404.
2. Email repetido, com maiúsculas diferentes → 409.
3. Usuário com `empresaId` inexistente → 404.
4. `/produtos` sem token → 401.
5. Filtro com `%` é texto literal, não curinga.
