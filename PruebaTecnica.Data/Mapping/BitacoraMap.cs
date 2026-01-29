using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.Data.Mapping
{
    public class BitacoraMap : IEntityTypeConfiguration<Bitacora>
    {
        public void Configure(EntityTypeBuilder<Bitacora> builder)
        {
            builder.ToTable("Bitacora");

            builder.HasKey(m => m.Id);
            builder.Property(x => x.IncidenciaId).IsRequired();
            builder.Property(x => x.IdEstado).IsRequired();
            builder.Property(x => x.FechaIngreso).IsRequired();
            builder.Property(x => x.IdUsuario).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Oberservaciones)
                .HasMaxLength(1000);
        }
    }
}