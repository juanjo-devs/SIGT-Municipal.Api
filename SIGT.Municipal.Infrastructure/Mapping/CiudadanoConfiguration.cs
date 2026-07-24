using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGT.Municipal.Core.Entities;

namespace SIGT.Municipal.Infrastructure.Mapping;

public class CiudadanoConfiguration : IEntityTypeConfiguration<Ciudadano>
{
    public void Configure(EntityTypeBuilder<Ciudadano> builder)
    {
        builder.ToTable("ciudadanos");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.NombreCompleto).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Ci).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Telefono).HasMaxLength(30);
        builder.Property(c => c.Email).HasMaxLength(200);
        builder.Property(c => c.Direccion).HasMaxLength(300);
        builder.Property(c => c.CreatedBy).HasMaxLength(100);

        builder.HasIndex(c => c.Ci).IsUnique();
    }
}
