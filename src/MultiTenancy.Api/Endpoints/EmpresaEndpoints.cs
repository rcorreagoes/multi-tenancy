using MultiTenancy.Application.Empresas;

namespace MultiTenancy.Api.Endpoints;

internal static class EmpresaEndpoints
{
    public static void MapEmpresas(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/empresas").WithTags("Empresas");

        grupo.MapPost("/", async (CriarEmpresa comando, EmpresaService service, CancellationToken ct) =>
            TypedResults.Created((string?)null, await service.CriarAsync(comando, ct)));

        grupo.MapGet("/", async (EmpresaService service, CancellationToken ct) =>
            TypedResults.Ok(await service.ListarAsync(ct)));
    }
}
