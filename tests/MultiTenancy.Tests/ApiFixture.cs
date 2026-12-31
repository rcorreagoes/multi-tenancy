using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MultiTenancy.Application.Comum;
using MultiTenancy.Application.Empresas;
using MultiTenancy.Application.Usuarios;
using Testcontainers.PostgreSql;

namespace MultiTenancy.Tests;

/// <summary>API real em memória, com um Postgres descartável em contêiner.</summary>
public class ApiFixture : IAsyncLifetime
{
    public const string Senha = "senha-segura";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();
    private WebApplicationFactory<Program> _api = null!;

    public string ConnectionString => _postgres.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();
        _api = CriarApi();
    }

    public WebApplicationFactory<Program> CriarApi() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(b => b
            .UseEnvironment("Development")
            .UseSetting("Logging:LogLevel:Default", "Warning")
            .UseSetting("ConnectionStrings:Postgres", ConnectionString));

    public async ValueTask DisposeAsync()
    {
        await _api.DisposeAsync();
        await _postgres.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    public HttpClient Anonimo() => _api.CreateClient();

    public static string Unico(string prefixo) => $"{prefixo}-{Guid.NewGuid():N}";

    public async Task<EmpresaDto> CriarEmpresaAsync()
    {
        var resposta = await Anonimo().PostAsJsonAsync("/empresas", new CriarEmpresa(Unico("Empresa")));
        resposta.EnsureSuccessStatusCode();
        return (await resposta.Content.ReadFromJsonAsync<EmpresaDto>())!;
    }

    public async Task<UsuarioDto> CriarUsuarioAsync(Guid empresaId, string? nome = null)
    {
        var resposta = await Anonimo().PostAsJsonAsync("/usuarios",
            new CadastrarUsuario(nome ?? "Ana", $"{Unico("ana")}@teste.com", Senha, empresaId));
        resposta.EnsureSuccessStatusCode();
        return (await resposta.Content.ReadFromJsonAsync<UsuarioDto>())!;
    }

    public async Task<HttpClient> EntrarAsync(string email, WebApplicationFactory<Program>? api = null)
    {
        var cliente = (api ?? _api).CreateClient();
        var resposta = await cliente.PostAsJsonAsync("/auth/login", new Login(email, Senha));
        resposta.EnsureSuccessStatusCode();
        var token = (await resposta.Content.ReadFromJsonAsync<TokenAcesso>())!;
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
        return cliente;
    }

    /// <summary>Cria empresa e usuário e devolve um cliente já logado.</summary>
    public async Task<(HttpClient Cliente, EmpresaDto Empresa)> NovoTenantAsync()
    {
        var empresa = await CriarEmpresaAsync();
        var usuario = await CriarUsuarioAsync(empresa.Id);
        return (await EntrarAsync(usuario.Email), empresa);
    }
}
