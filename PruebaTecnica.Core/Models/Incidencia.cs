using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.Core.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Incidencia
    {
        
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Descripcion { get; set; }

        public int IdCategoriga { get; set; }
        public int IdNivelSeveridad { get; set; }
        public int IdEstado { get; set; }
        public DateTime FechaRegistro { get; set; }
        public Categoria Categoria { get; set; }
        public NivelSeveridad NivelSeveridad { get; set; }
        public Estado Estado { get; set; }
        public List<Bitacora> Bitacora { get; set; }
    }

}
