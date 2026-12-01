using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NuviaApi.Modules.Auth.Models;

namespace NuviaApi.Modules.Auth.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.HasIndex(usuario => usuario.email)
            .HasDatabaseName("IX_Usuarios_email")
            .IsUnique();
    }
}
