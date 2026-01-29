using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.Core.Models
{
    public class Bitacora
    {
        public int Id { get; set; }
        public int IncidenciaId { get; set; }
        public int IdEstado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string IdUsuario { get; set; }
        public string? Oberservaciones { get; set; }
    }
}
