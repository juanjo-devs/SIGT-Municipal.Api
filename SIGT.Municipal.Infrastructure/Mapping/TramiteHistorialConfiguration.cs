using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGT.Municipal.Core.Entities;

namespace SIGT.Municipal.Infrastructure.Mapping;

public class TramiteHistorialConfiguration : IEntityTypeConfiguration<TramiteHistorial>
{
    public void Configure(EntityTypeBuilder<TramiteHistorial> builder)
    {
        builder.ToTable("tramites_historial");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Comentario).HasMaxLength(1000);
        builder.Property(h => h.UsuarioCambio).HasMaxLength(100);

        builder.Property(h => h.EstadoAnterior).HasConversion<int?>();
        builder.Property(h => h.EstadoNuevo).HasConversion<int>();

        builder.HasOne(h => h.Tramite)
            .WithMany(t => t.Historial)
            .HasForeignKey(h => h.TramiteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(h => h.TramiteId);
        builder.HasIndex(h => h.FechaCambio);
    }
}
