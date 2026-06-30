using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Infrastructure.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.HasKey(usuario => usuario.Id);

        builder.Property(usuario => usuario.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(usuario => usuario.Apellido)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(usuario => usuario.Email)
            .HasConversion<Email.EfCoreValueConverter>()
            .HasColumnName("Email")
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(usuario => usuario.IsDeleted)
            .IsRequired();

        builder.Property(usuario => usuario.DeletedAt);

        builder.HasIndex(usuario => usuario.Email)
            .IsUnique();

        builder.HasQueryFilter(usuario => !usuario.IsDeleted);
    }
}
