using MultiTenancy.Domain.Comum;

namespace MultiTenancy.Domain.Empresas;

public class Empresa
{
    public const int NomeTamanhoMaximo = 150;

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = null!;
    public SchemaTenant Schema => SchemaTenant.Para(Id);

    private Empresa() { }

    public Empresa(string? nome)
    {
        Id = Guid.CreateVersion7();
        Nome = Texto.Obrigatorio(nome, "Nome", NomeTamanhoMaximo);
    }
}
