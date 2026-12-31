using Microsoft.AspNetCore.Http.HttpResults;
using MultiTenancy.Application.Comum;
using MultiTenancy.Application.Usuarios;
using MultiTenancy.Domain.Usuarios;

namespace MultiTenancy.Api.Endpoints;

internal static class UsuarioEndpoints
{
    public static void MapUsuarios(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/usuarios").WithTags("Usuarios");

        grupo.MapPost("/", async (CadastrarUsuario comando, UsuarioService service, CancellationToken ct) =>
            TypedResults.Created((string?)null, await service.CadastrarAsync(comando, ct)));

        grupo.MapGet("/", async (
                string? nome, string? email, Guid? empresaId, UsuarioService service, CancellationToken ct) =>
            TypedResults.Ok(await service.FiltrarAsync(new FiltroUsuario(nome, email, empresaId), ct)))
            .RequireAuthorization();

        app.MapPost("/auth/login", async Task<Results<Ok<TokenAcesso>, ProblemHttpResult>> (
                Login comando, LoginService service, CancellationToken ct) =>
            await service.EntrarAsync(comando, ct) is { } token
                ? TypedResults.Ok(token)
                : TypedResults.Problem("Email ou senha inválidos.", statusCode: StatusCodes.Status401Unauthorized))
            .WithTags("Auth");
    }
}
