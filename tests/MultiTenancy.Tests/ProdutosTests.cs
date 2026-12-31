using System.Net;
using System.Net.Http.Json;
using MultiTenancy.Application.Produtos;
using Npgsql;

namespace MultiTenancy.Tests;

public class ProdutosTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<ProdutoDto> CriarAsync(HttpClient cliente, string nome)
    {
        var resposta = await cliente.PostAsJsonAsync("/produtos", new SalvarProduto(nome), Ct);
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        return (await resposta.Content.ReadFromJsonAsync<ProdutoDto>(Ct))!;
    }

    private static async Task<ProdutoDto[]> ListarAsync(HttpClient cliente) =>
        (await cliente.GetFromJsonAsync<ProdutoDto[]>("/produtos", Ct))!;

    [Fact]
    public async Task Crud_completo()
    {
        var (cliente, _) = await api.NovoTenantAsync();

        var criado = await CriarAsync(cliente, "Café");
        Assert.Equal(criado, await cliente.GetFromJsonAsync<ProdutoDto>($"/produtos/{criado.Id}", Ct));

        var put = await cliente.PutAsJsonAsync($"/produtos/{criado.Id}", new SalvarProduto("Chá"), Ct);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal([new ProdutoDto(criado.Id, "Chá")], await ListarAsync(cliente));

        var delete = await cliente.DeleteAsync($"/produtos/{criado.Id}", Ct);
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Empty(await ListarAsync(cliente));
    }

    [Fact]
    public async Task Cada_empresa_so_ve_os_proprios_produtos()
    {
        var (a, empresaA) = await api.NovoTenantAsync();
        var (b, empresaB) = await api.NovoTenantAsync();

        var produtoA = await CriarAsync(a, "Produto da A");
        var produtoB = await CriarAsync(b, "Produto da B");

        // Mesmo id nas duas empresas, registros diferentes.
        Assert.Equal(produtoA.Id, produtoB.Id);
        Assert.Equal([produtoA], await ListarAsync(a));
        Assert.Equal([produtoB], await ListarAsync(b));

        // Confere direto no banco, sem passar pela aplicação.
        Assert.Equal("Produto da A", await NomeNoBancoAsync(empresaA.Schema));
        Assert.Equal("Produto da B", await NomeNoBancoAsync(empresaB.Schema));
    }

    [Fact]
    public async Task Empresa_nao_alcanca_por_id_produto_de_outra()
    {
        var (a, _) = await api.NovoTenantAsync();
        var (b, _) = await api.NovoTenantAsync();
        var produto = await CriarAsync(a, "Só da A");
        var url = $"/produtos/{produto.Id}";

        Assert.Equal(HttpStatusCode.NotFound, (await b.GetAsync(url, Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await b.PutAsJsonAsync(url, new SalvarProduto("invadido"), Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await b.DeleteAsync(url, Ct)).StatusCode);
        Assert.Equal([produto], await ListarAsync(a));
    }

    [Fact]
    public async Task Requisicoes_simultaneas_nao_misturam_tenants()
    {
        var (a, _) = await api.NovoTenantAsync();
        var (b, _) = await api.NovoTenantAsync();

        await Task.WhenAll(Enumerable.Range(0, 40).Select(i => i % 2 == 0 ? CriarAsync(a, "A") : CriarAsync(b, "B")));

        var (daA, daB) = (await ListarAsync(a), await ListarAsync(b));
        Assert.Equal((20, 20), (daA.Length, daB.Length));
        Assert.All(daA, p => Assert.Equal("A", p.Nome));
        Assert.All(daB, p => Assert.Equal("B", p.Nome));
    }

    [Fact]
    public async Task Sem_token_devolve_401() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Anonimo().GetAsync("/produtos", Ct)).StatusCode);

    [Fact]
    public async Task Nome_vazio_devolve_400()
    {
        var (cliente, _) = await api.NovoTenantAsync();
        var resposta = await cliente.PostAsJsonAsync("/produtos", new SalvarProduto(" "), Ct);
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Reiniciar_a_api_preserva_os_dados_dos_tenants()
    {
        var empresa = await api.CriarEmpresaAsync();
        var usuario = await api.CriarUsuarioAsync(empresa.Id);
        var produto = await CriarAsync(await api.EntrarAsync(usuario.Email), "Persistente");

        await using var outraInstancia = api.CriarApi();
        var cliente = await api.EntrarAsync(usuario.Email, outraInstancia);

        Assert.Equal([produto], await ListarAsync(cliente));
    }

    private async Task<object?> NomeNoBancoAsync(string schema)
    {
        await using var conexao = new NpgsqlConnection(api.ConnectionString);
        await conexao.OpenAsync(Ct);
        await using var comando = new NpgsqlCommand($"SELECT nome FROM \"{schema}\".produto", conexao);
        return await comando.ExecuteScalarAsync(Ct);
    }
}
