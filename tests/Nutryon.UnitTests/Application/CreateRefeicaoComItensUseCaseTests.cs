using AutoMapper;
using Moq;
using Nutryon.Application;
using Nutryon.Application.Users;
using Nutryon.Domain.Abstractions;
using Nutryon.Domain.Entities;

namespace Nutryon.UnitTests.Application;

public class UpdateUsuarioUseCaseTests
{
    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        return config.CreateMapper();
    }

    [Fact]
    public async Task Handle_UsuarioNaoEncontrado_DeveLancarKeyNotFoundException()
    {
        // Arrange
        var repo = new Mock<IUsuarioRepository>();
        var uow  = new Mock<IUnitOfWork>();
        var useCase = new UpdateUsuarioUseCase(repo.Object, uow.Object, CreateMapper());
        var dto = new UsuarioUpdateDto("Novo Nome", "novo@fiap.com", null);

        repo.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Usuario?)null);

        // Act
        var action = () => useCase.Handle(99, dto, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(action);
        uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DadosValidos_DeveAtualizarCamposESalvar()
    {
        // Arrange
        var repo = new Mock<IUsuarioRepository>();
        var uow  = new Mock<IUnitOfWork>();
        var useCase = new UpdateUsuarioUseCase(repo.Object, uow.Object, CreateMapper());
        var dto = new UsuarioUpdateDto("Nome Atualizado", "atualizado@fiap.com", null);
        var usuario = new Usuario { IdUsuario = 1, NomeUsuario = "Antigo", Email = "antigo@fiap.com" };

        repo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await useCase.Handle(1, dto, CancellationToken.None);

        // Assert
        Assert.Equal("Nome Atualizado", usuario.NomeUsuario);
        Assert.Equal("atualizado@fiap.com", usuario.Email);
        Assert.NotNull(usuario.DtAtualizacao);
        uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}