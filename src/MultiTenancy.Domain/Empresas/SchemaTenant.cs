namespace MultiTenancy.Domain.Empresas;

/// <summary>
/// Nome do schema de uma empresa. Só pode ser obtido a partir do id,
/// então nunca contém texto digitado por alguém.
/// </summary>
public readonly record struct SchemaTenant
{
    public string Nome { get; }

    private SchemaTenant(string nome) => Nome = nome;

    public static SchemaTenant Para(Guid empresaId) => new($"empresa_{empresaId:N}");

    public override string ToString() => Nome;
}
