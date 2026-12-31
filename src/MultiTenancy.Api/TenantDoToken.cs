using MultiTenancy.Application.Comum;
using MultiTenancy.Domain.Empresas;
using MultiTenancy.Infrastructure.Seguranca;

namespace MultiTenancy.Api;

/// <summary>Descobre o tenant só pelo JWT, já validado. Nada enviado à parte pelo cliente é considerado.</summary>
internal class TenantDoToken(IHttpContextAccessor accessor) : ITenantAtual
{
    public SchemaTenant Schema =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirst(ClaimsToken.EmpresaId)?.Value, out var empresaId)
            ? SchemaTenant.Para(empresaId)
            : throw new InvalidOperationException("Requisição sem tenant: o endpoint exige login?");
}
