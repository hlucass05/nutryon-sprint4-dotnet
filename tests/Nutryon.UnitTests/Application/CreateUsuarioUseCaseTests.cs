using AutoMapper;
using Moq;
using Nutryon.Application;
using Nutryon.Application.Users;
using Nutryon.Domain.Abstractions;
using Nutryon.Domain.Entities;

namespace Nutryon.UnitTests.Application;

public class CreateUsuarioUseCaseTests
{
    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        return config.CreateMapper();
    }

    [Fact]
    public async Task Handle_EmailJaCadastrado_DeveLancarInvalidOperationException()
    {
        // Arrange
        var repo = new Mock<IUsuarioRepository>();
        var uow = new Mock<IUnitOfWork>();
        var mapper = CreateMapper();
        var useCase = new CreateUsuarioUseCase(repo.Object, uow.Object, mapper);
        var dto = new UsuarioCreateDto("Henrique", "henrique@fiap.com", null);

        repo.Setup(x => x.EmailExistsAsync(dto.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var action = () => useCase.Handle(dto, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(action);
        repo.Verify(x => x.AddAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Never);
        uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DadosValidos_DeveAdicionarUsuarioESalvar()
    {
        // Arrange
        var repo = new Mock<IUsuarioRepository>();
        var uow = new Mock<IUnitOfWork>();
        var mapper = CreateMapper();
        var useCase = new CreateUsuarioUseCase(repo.Object, uow.Object, mapper);
        var dto = new UsuarioCreateDto("Henrique", "henrique@fiap.com", null);

        repo.Setup(x => x.EmailExistsAsync(dto.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        repo.Setup(x => x.AddAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()))
            .Callback<Usuario, CancellationToken>((usuario, _) => usuario.IdUsuario = 10);
        uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var id = await useCase.Handle(dto, CancellationToken.None);

        // Assert
        Assert.Equal(10, id);
        repo.Verify(x => x.AddAsync(It.Is<Usuario>(u => u.NomeUsuario == dto.NomeUsuario && u.Email == dto.Email), It.IsAny<CancellationToken>()), Times.Once);
        uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
