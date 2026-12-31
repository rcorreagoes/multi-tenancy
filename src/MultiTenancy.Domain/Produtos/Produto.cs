using MultiTenancy.Domain.Comum;

namespace MultiTenancy.Domain.Produtos;

/// <summary>Não conhece empresa: o isolamento é feito pelo schema.</summary>
public class Produto
{
    public const int NomeTamanhoMaximo = 200;

    public int Id { get; private set; }
    public string Nome { get; private set; } = null!;

    private Produto() { }

    public Produto(string? nome) => Renomear(nome);

    public void Renomear(string? nome) => Nome = Texto.Obrigatorio(nome, "Nome", NomeTamanhoMaximo);
}
