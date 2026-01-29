using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.Core.DTO
{
    public class IncidenciaDTO
    {
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public int IdCategoria { get; set; }
        public int IdNivelSeveridad { get; set; }
        public string IdUsuario { get; set; }
    }
}
