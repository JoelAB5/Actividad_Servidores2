using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Bogus;
using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure.Data;

public static class ApplicationDbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Si hay migraciones pendientes, las aplica (opcional)
        // await context.Database.MigrateAsync();

        // Seed de Usuarios
        if (!await context.Usuarios.AnyAsync())
        {
            var emailList = new HashSet<string>();
            var usuarioFaker = new Faker<Usuario>("es")
                .CustomInstantiator(f =>
                {
                    string emailStr;
                    do
                    {
                        emailStr = f.Internet.Email().ToLowerInvariant();
                    } while (!emailList.Add(emailStr));

                    return new Usuario(
                        nombre: f.Name.FirstName(),
                        apellido: f.Name.LastName(),
                        email: Email.From(emailStr)
                    );
                });

            var usuarios = usuarioFaker.Generate(10);
            context.Usuarios.AddRange(usuarios);
        }

        await context.SaveChangesAsync();
    }
}
