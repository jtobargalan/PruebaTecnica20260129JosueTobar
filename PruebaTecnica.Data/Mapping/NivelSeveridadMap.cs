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
    public class NivelSeveridadMap : IEntityTypeConfiguration<NivelSeveridad>
    {
        public void Configure(EntityTypeBuilder<NivelSeveridad> builder)
        {
            builder.ToTable("NivelSeveridad");

            builder.HasKey(m => m.Id);
            builder.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
        }
    }
}