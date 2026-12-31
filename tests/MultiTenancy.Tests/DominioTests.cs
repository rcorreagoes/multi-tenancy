using MultiTenancy.Domain.Comum;
using MultiTenancy.Domain.Empresas;
using MultiTenancy.Domain.Produtos;
using MultiTenancy.Domain.Usuarios;

namespace MultiTenancy.Tests;

public class DominioTests
{
    [Fact]
    public void Schema_e_derivado_do_id_da_empresa()
    {
        var empresa = new Empresa("Padaria \"; DROP SCHEMA public;--");

        Assert.Matches("^empresa_[0-9a-f]{32}$", empresa.Schema.Nome);
        Assert.Equal(SchemaTenant.Para(empresa.Id), empresa.Schema);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Nome_vazio_e_recusado(string? nome)
    {
        Assert.Throws<DomainException>(() => new Empresa(nome));
        Assert.Throws<DomainException>(() => new Produto(nome));
    }

    [Fact]
    public void Nome_de_produto_acima_do_limite_e_recusado() =>
        Assert.Throws<DomainException>(() => new Produto(new string('x', Produto.NomeTamanhoMaximo + 1)));

    [Fact]
    public void Email_e_normalizado() => Assert.Equal("ana@a.com", new Email("  Ana@A.com ").Valor);

    [Theory]
    [InlineData(null)]
    [InlineData("sem-arroba")]
    [InlineData("Ana <ana@a.com>")]
    public void Email_invalido_e_recusado(string? email) =>
        Assert.Throws<DomainException>(() => new Email(email));
}
