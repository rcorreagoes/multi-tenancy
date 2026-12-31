using MultiTenancy.Domain.Comum;

namespace MultiTenancy.Domain.Usuarios;

public class Usuario
{
    public const int NomeTamanhoMaximo = 150;

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public string SenhaHash { get; private set; } = null!;
    public Guid EmpresaId { get; private set; }

    private Usuario() { }

    public Usuario(string? nome, Email email, string senhaHash, Guid empresaId)
    {
        if (empresaId == Guid.Empty)
            throw new DomainException("Empresa é obrigatória.");

        Id = Guid.CreateVersion7();
        Nome = Texto.Obrigatorio(nome, "Nome", NomeTamanhoMaximo);
        Email = email;
        SenhaHash = senhaHash;
        EmpresaId = empresaId;
    }
}
