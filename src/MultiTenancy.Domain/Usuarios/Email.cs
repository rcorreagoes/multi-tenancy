using System.Net.Mail;
using MultiTenancy.Domain.Comum;

namespace MultiTenancy.Domain.Usuarios;

/// <summary>Email válido, sempre em minúsculas.</summary>
public record Email
{
    public const int TamanhoMaximo = 254;

    public string Valor { get; }

    public Email(string? valor)
    {
        var texto = Texto.Obrigatorio(valor, "Email", TamanhoMaximo).ToLowerInvariant();
        if (!MailAddress.TryCreate(texto, out var endereco) || endereco.Address != texto)
            throw new DomainException("Email inválido.");
        Valor = texto;
    }

    public override string ToString() => Valor;
}
