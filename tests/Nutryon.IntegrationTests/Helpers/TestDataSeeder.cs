using Nutryon.Domain.Entities;
using Nutryon.Infrastructure.Persistence;

namespace Nutryon.IntegrationTests.Helpers;

public static class TestDataSeeder
{
    public static void SeedUsuarios(NutryonDbContext context)
    {
        if (context.Usuarios.Any())
        {
            return;
        }

        context.Usuarios.Add(new Usuario
        {
            IdUsuario = 1,
            NomeUsuario = "Usuário Seed",
            Email = "seed@fiap.com",
            DtCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
        });

        context.SaveChanges();
    }
}
