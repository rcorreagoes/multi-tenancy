using MultiTenancy.Application.Produtos;

namespace MultiTenancy.Api.Endpoints;

internal static class ProdutoEndpoints
{
    public static void MapProdutos(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/produtos").WithTags("Produtos").RequireAuthorization();

        grupo.MapGet("/", async (ProdutoService service, CancellationToken ct) =>
            TypedResults.Ok(await service.ListarAsync(ct)));

        grupo.MapGet("/{id:int}", async (int id, ProdutoService service, CancellationToken ct) =>
            TypedResults.Ok(await service.ObterAsync(id, ct)));

        grupo.MapPost("/", async (SalvarProduto comando, ProdutoService service, CancellationToken ct) =>
        {
            var produto = await service.CriarAsync(comando, ct);
            return TypedResults.Created($"/produtos/{produto.Id}", produto);
        });

        grupo.MapPut("/{id:int}", async (
                int id, SalvarProduto comando, ProdutoService service, CancellationToken ct) =>
            TypedResults.Ok(await service.AtualizarAsync(id, comando, ct)));

        grupo.MapDelete("/{id:int}", async (int id, ProdutoService service, CancellationToken ct) =>
        {
            await service.RemoverAsync(id, ct);
            return TypedResults.NoContent();
        });
    }
}
