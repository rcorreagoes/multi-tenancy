namespace MultiTenancy.Domain.Comum;

internal static class Texto
{
    public static string Obrigatorio(string? valor, string campo, int tamanhoMaximo)
    {
        var texto = valor?.Trim();
        if (string.IsNullOrEmpty(texto))
            throw new DomainException($"{campo} é obrigatório.");
        if (texto.Length > tamanhoMaximo)
            throw new DomainException($"{campo} deve ter no máximo {tamanhoMaximo} caracteres.");
        return texto;
    }
}
