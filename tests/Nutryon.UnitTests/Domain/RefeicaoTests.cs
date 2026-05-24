using Nutryon.Domain.Entities;

namespace Nutryon.UnitTests.Domain;

public class RefeicaoTests
{
    [Fact]
    public void NovaRefeicao_QuandoInstanciada_DeveIniciarSituacaoAtiva()
    {
        // Arrange
        var refeicao = new Refeicao();

        // Act
        var situacao = refeicao.Situacao;

        // Assert
        Assert.Equal("ATIVA", situacao);
    }
}
