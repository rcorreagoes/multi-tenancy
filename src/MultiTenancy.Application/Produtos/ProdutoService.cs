using MultiTenancy.Domain.Comum;
using MultiTenancy.Domain.Produtos;

namespace MultiTenancy.Application.Produtos;

public record SalvarProduto(string? Nome);

public record ProdutoDto(int Id, string Nome);

public class ProdutoService(IProdutoRepository produtos)
{
    public async Task<IReadOnlyList<ProdutoDto>> ListarAsync(CancellationToken ct) =>
        [.. (await produtos.ListarAsync(ct)).Select(ParaDto)];

    public async Task<ProdutoDto> ObterAsync(int id, CancellationToken ct) =>
        ParaDto(await BuscarAsync(id, ct));

    public async Task<ProdutoDto> CriarAsync(SalvarProduto comando, CancellationToken ct)
    {
        var produto = new Produto(comando.Nome);
        await produtos.AdicionarAsync(produto, ct);
        return ParaDto(produto);
    }

    public async Task<ProdutoDto> AtualizarAsync(int id, SalvarProduto comando, CancellationToken ct)
    {
        var produto = await BuscarAsync(id, ct);
        produto.Renomear(comando.Nome);
        await produtos.AtualizarAsync(produto, ct);
        return ParaDto(produto);
    }

    public async Task RemoverAsync(int id, CancellationToken ct) =>
        await produtos.RemoverAsync(await BuscarAsync(id, ct), ct);

    private async Task<Produto> BuscarAsync(int id, CancellationToken ct) =>
        await produtos.ObterAsync(id, ct) ?? throw new NaoEncontradoException("Produto não encontrado.");

    private static ProdutoDto ParaDto(Produto p) => new(p.Id, p.Nome);
}
