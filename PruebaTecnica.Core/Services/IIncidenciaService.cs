using PruebaTecnica.Core.DTO;
using PruebaTecnica.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.Core.Services
{
    public interface IIncidenciaService
    {
        Task<Incidencia> AddIncidenciaAsync(IncidenciaDTO data);
    }
}
