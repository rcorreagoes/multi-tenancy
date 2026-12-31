# Multi-tenancy por schema com .NET e PostgreSQL

**Status:** aprovado em 2026-12-31

## Intenção
Projeto de estudo: ver o isolamento de tenants por schema funcionando numa API pequena, organizada com DDD.

## Objetivos
- Base global (schema `public`) com empresas e usuários; login global.
- Um schema por empresa, com a tabela `produto` (id, nome).
- CRUD de produtos que opera somente no schema da empresa do usuário logado.

## Fora do escopo
Usuário em várias empresas, papéis/permissões, refresh token, edição/exclusão de empresa ou usuário, front-end.

## URLs
| URL | Login | O que faz |
|---|---|---|
| `POST /empresas` | não | cria empresa, schema e tabela `produto` |
| `GET /empresas` | não | lista empresas |
| `POST /usuarios` | não | cadastra usuário (nome, email, senha, empresaId) |
| `GET /usuarios?nome=&email=&empresaId=` | sim | filtra usuários de **todas** as empresas |
| `POST /auth/login` | não | devolve JWT com a empresa do usuário |
| `GET/POST/PUT/DELETE /produtos` | sim | CRUD no schema da empresa do token |

## Abordagens
1. **`search_path` por conexão (escolhida):** um modelo e as mesmas migrations para todos os schemas; custo: um pool de conexões por empresa.
2. Schema fixado no modelo do EF: SQL explícito, mas exige cache de modelo por tenant e complica migrations.
3. Coluna `empresa_id`: mais simples, mas não atende ao pedido de um schema por empresa.

## Estrutura
- `Domain`: Empresa, Usuario, Produto, regras, interfaces de repositório
- `Application`: casos de uso
- `Infrastructure`: DbContext global e DbContext de tenant, migrations, JWT, hash de senha
- `Api`: endpoints, Swagger, resolução do tenant pelo token
- `Tests`: inclui prova de que a empresa A não vê produtos da B

## Restrições e decisões
- .NET 11; Postgres em Docker na porta 5433 (a 5432 está ocupada na máquina).
- Cada usuário pertence a uma única empresa.
- O nome do schema é gerado pelo sistema, nunca digitado.
- O tenant vem apenas do token, nunca de parâmetro ou cabeçalho enviado pelo cliente.
- Cadastros abertos e filtro entre empresas servem para estudo, não para produção.

## A critério de quem implementa
Bibliotecas auxiliares, formato dos erros, nomes internos e detalhes dos testes.
