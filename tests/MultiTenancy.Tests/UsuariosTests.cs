using System.Net;
using System.Net.Http.Json;
using MultiTenancy.Application.Empresas;
using MultiTenancy.Application.Usuarios;

namespace MultiTenancy.Tests;

public class UsuariosTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private Task<HttpResponseMessage> CadastrarAsync(string email, string senha, Guid empresaId) =>
        api.Anonimo().PostAsJsonAsync("/usuarios", new CadastrarUsuario("Ana", email, senha, empresaId), Ct);

    [Fact]
    public async Task Email_repetido_devolve_409_mesmo_com_maiusculas()
    {
        var empresa = await api.CriarEmpresaAsync();
        var usuario = await api.CriarUsuarioAsync(empresa.Id);

        var resposta = await CadastrarAsync(usuario.Email.ToUpperInvariant(), ApiFixture.Senha, empresa.Id);

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
    }

    [Fact]
    public async Task Empresa_inexistente_devolve_404() =>
        Assert.Equal(HttpStatusCode.NotFound,
            (await CadastrarAsync("x@teste.com", ApiFixture.Senha, Guid.NewGuid())).StatusCode);

    [Fact]
    public async Task Senha_curta_devolve_400() =>
        Assert.Equal(HttpStatusCode.BadRequest,
            (await CadastrarAsync("y@teste.com", "123", Guid.NewGuid())).StatusCode);

    [Fact]
    public async Task Nome_de_empresa_repetido_devolve_409()
    {
        var empresa = await api.CriarEmpresaAsync();
        var resposta = await api.Anonimo().PostAsJsonAsync("/empresas", new CriarEmpresa(empresa.Nome), Ct);
        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
    }

    [Fact]
    public async Task Login_com_senha_errada_ou_email_desconhecido_devolve_401()
    {
        var usuario = await api.CriarUsuarioAsync((await api.CriarEmpresaAsync()).Id);

        foreach (var login in new[] { new Login(usuario.Email, "errada-123"), new Login("ninguem@teste.com", "errada-123") })
        {
            var resposta = await api.Anonimo().PostAsJsonAsync("/auth/login", login, Ct);
            Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
        }
    }

    [Fact]
    public async Task Filtro_exige_login() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Anonimo().GetAsync("/usuarios", Ct)).StatusCode);

    [Fact]
    public async Task Filtra_usuarios_de_todas_as_empresas()
    {
        var (empresaA, empresaB) = (await api.CriarEmpresaAsync(), await api.CriarEmpresaAsync());
        var marca = ApiFixture.Unico("Bruno");
        var a = await api.CriarUsuarioAsync(empresaA.Id, marca + " 100%");
        var b = await api.CriarUsuarioAsync(empresaB.Id, marca + " Silva");
        var cliente = await api.EntrarAsync(a.Email);

        async Task<UsuarioDto[]> Filtrar(string query) =>
            (await cliente.GetFromJsonAsync<UsuarioDto[]>("/usuarios?" + query, Ct))!;

        Assert.Equal([a, b], await Filtrar($"nome={marca.ToUpperInvariant()}"));
        Assert.Equal([b], await Filtrar($"nome={marca}&empresaId={empresaB.Id}"));
        Assert.Equal([b], await Filtrar($"email={b.Email.ToUpperInvariant()}"));

        // "%" é texto literal, não curinga.
        Assert.Equal([a], await Filtrar($"empresaId={empresaA.Id}&nome=%25"));
        Assert.Empty(await Filtrar($"empresaId={empresaB.Id}&nome=%25"));
    }
}
