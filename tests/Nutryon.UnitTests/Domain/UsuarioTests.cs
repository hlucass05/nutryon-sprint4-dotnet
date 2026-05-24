using Nutryon.Domain.Entities;

namespace Nutryon.UnitTests.Domain;

public class UsuarioTests
{
    [Fact]
    public void NovoUsuario_QuandoInstanciado_DeveIniciarSemRefeicoes()
    {
        // Arrange & Act
        var usuario = new Usuario();

        // Assert
        Assert.Empty(usuario.Refeicoes);
    }

    [Fact]
    public void NovoUsuario_QuandoInstanciado_DevePermitirAtribuirNomeEEmail()
    {
        // Arrange & Act
        var usuario = new Usuario
        {
            NomeUsuario = "Lucas",
            Email = "lucas@fiap.com"
        };

        // Assert
        Assert.Equal("Lucas", usuario.NomeUsuario);
        Assert.Equal("lucas@fiap.com", usuario.Email);
    }

    [Fact]
    public void NovoUsuario_QuandoInstanciado_DeveTerDtNascNula()
    {
        // Arrange & Act
        var usuario = new Usuario();

        // Assert
        Assert.Null(usuario.DtNasc);
    }
}