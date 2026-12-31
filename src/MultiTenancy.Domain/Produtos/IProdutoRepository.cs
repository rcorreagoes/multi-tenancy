namespace MultiTenancy.Domain.Produtos;

/// <summary>Opera sempre no schema da empresa do usuário logado.</summary>
public interface IProdutoRepository
{
    Task<IReadOnlyList<Produto>> ListarAsync(CancellationToken ct);
    Task<Produto?> ObterAsync(int id, CancellationToken ct);
    Task AdicionarAsync(Produto produto, CancellationToken ct);
    Task AtualizarAsync(Produto produto, CancellationToken ct);
    Task RemoverAsync(Produto produto, CancellationToken ct);
}
