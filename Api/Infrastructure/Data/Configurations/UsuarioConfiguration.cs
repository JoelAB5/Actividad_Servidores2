using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Infrastructure.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Apellido)
            .IsRequired()
            .HasMaxLength(100);

        // Mapeo directo usando el Value Converter generado por Vogen para Email
        builder.Property(u => u.Email)
            .HasConversion<Email.EfCoreValueConverter>()
            .HasColumnName("Email")
            .HasMaxLength(256)
            .IsRequired();

        // Configurar índice único para el correo
        builder.HasIndex(u => u.Email)
            .IsUnique();
    }
}
