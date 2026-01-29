using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.Data.Mapping
{
    public class IncidenciaMap : IEntityTypeConfiguration<Incidencia>
    {
        public void Configure(EntityTypeBuilder<Incidencia> builder)
        {
            builder.ToTable("Incidencia");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Titulo)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Descripcion)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.FechaRegistro)
                .IsRequired();

            builder.Property(x => x.IdNivelSeveridad)
                .IsRequired();

            builder.Property(x => x.IdCategoriga)
                .IsRequired();

            builder.HasOne(x => x.Categoria)
                        .WithMany()
                        .HasForeignKey(x => x.IdCategoriga)
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

            builder.HasOne(x => x.NivelSeveridad)
                .WithMany().HasForeignKey(x => x.IdNivelSeveridad).OnDelete(DeleteBehavior.Restrict).IsRequired();

            builder.HasOne(x => x.Estado).WithMany().HasForeignKey(x => x.IdEstado).OnDelete(DeleteBehavior.Restrict).IsRequired();

            builder.HasMany(i => i.Bitacora).WithOne().HasForeignKey("IncidenciaId");
        }
    }
}
