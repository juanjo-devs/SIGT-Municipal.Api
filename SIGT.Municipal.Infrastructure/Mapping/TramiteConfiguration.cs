using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGT.Municipal.Core.Entities;

namespace SIGT.Municipal.Infrastructure.Mapping;

public class TramiteConfiguration : IEntityTypeConfiguration<Tramite>
{
    public void Configure(EntityTypeBuilder<Tramite> builder)
    {
        builder.ToTable("tramites");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedOnAdd();

        builder.Property(t => t.Descripcion).IsRequired().HasMaxLength(2000);
        builder.Property(t => t.Direccion).HasMaxLength(300);
        builder.Property(t => t.TelefonoContacto).HasMaxLength(30);
        builder.Property(t => t.CreatedBy).HasMaxLength(100);
        builder.Property(t => t.UpdatedBy).HasMaxLength(100);

        builder.Property(t => t.Tipo).HasConversion<int>();
        builder.Property(t => t.Estado).HasConversion<int>();
        builder.Property(t => t.Prioridad).HasConversion<int>();

        builder.HasOne(t => t.Ciudadano)
            .WithMany(c => c.Tramites)
            .HasForeignKey(t => t.CiudadanoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => t.Estado);
        builder.HasIndex(t => t.Prioridad);
        builder.HasIndex(t => t.Tipo);
        builder.HasIndex(t => t.FechaRegistro);
    }
}
