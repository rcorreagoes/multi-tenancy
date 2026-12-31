using Microsoft.Extensions.DependencyInjection;
using MultiTenancy.Application.Empresas;
using MultiTenancy.Application.Produtos;
using MultiTenancy.Application.Usuarios;

namespace MultiTenancy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) => services
        .AddScoped<EmpresaService>()
        .AddScoped<UsuarioService>()
        .AddScoped<LoginService>()
        .AddScoped<ProdutoService>();
}
