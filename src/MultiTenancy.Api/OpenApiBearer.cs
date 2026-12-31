using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace MultiTenancy.Api;

internal static class OpenApiBearer
{
    public const string Esquema = "Bearer";

    /// <summary>Documenta o JWT e marca com cadeado só os endpoints que exigem login.</summary>
    public static OpenApiOptions AddAutenticacaoBearer(this OpenApiOptions options)
    {
        options.AddDocumentTransformer((documento, _, _) =>
        {
            documento.Components ??= new OpenApiComponents();
            documento.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            documento.Components.SecuritySchemes[Esquema] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Cole aqui o token devolvido por /auth/login."
            };
            return Task.CompletedTask;
        });

        options.AddOperationTransformer((operacao, contexto, _) =>
        {
            if (contexto.Description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>().Any())
            {
                operacao.Security ??= [];
                operacao.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(Esquema, contexto.Document)] = []
                });
            }
            return Task.CompletedTask;
        });

        return options;
    }
}
