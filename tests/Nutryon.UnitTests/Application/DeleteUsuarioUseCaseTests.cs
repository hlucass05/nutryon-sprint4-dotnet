using Moq;
using Nutryon.Application.Users;
using Nutryon.Domain.Abstractions;
using Nutryon.Domain.Entities;

namespace Nutryon.UnitTests.Application;

public class DeleteUsuarioUseCaseTests
{
    [Fact]
    public async Task Handle_UsuarioNaoEncontrado_DeveLancarKeyNotFoundException()
    {
        // Arrange
        var repo = new Mock<IUsuarioRepository>();
        var uow = new Mock<IUnitOfWork>();
        var useCase = new DeleteUsuarioUseCase(repo.Object, uow.Object);

        repo.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Usuario?)null);

        // Act
        var action = () => useCase.Handle(99, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(action);
    }

    [Fact]
    public async Task Handle_UsuarioEncontrado_DeveRemoverESalvar()
    {
        // Arrange
        var repo = new Mock<IUsuarioRepository>();
        var uow = new Mock<IUnitOfWork>();
        var useCase = new DeleteUsuarioUseCase(repo.Object, uow.Object);
        var usuario = new Usuario { IdUsuario = 1, NomeUsuario = "Lucas", Email = "lucas@fiap.com" };

        repo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await useCase.Handle(1, CancellationToken.None);

        // Assert
        repo.Verify(x => x.RemoveAsync(usuario, It.IsAny<CancellationToken>()), Times.Once);
        uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}