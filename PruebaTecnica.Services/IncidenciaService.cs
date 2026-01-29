using PruebaTecnica.Core.DTO;
using PruebaTecnica.Core.Models;
using PruebaTecnica.Core.Repositories;
using PruebaTecnica.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.Services
{
    public class IncidenciaService : IIncidenciaService
    {
        private readonly IincidenciaRepository _incidenciaRepository;
        public IncidenciaService(IincidenciaRepository incidenciaRepository)
        {
            _incidenciaRepository = incidenciaRepository;
        }

        public async Task<Incidencia> AddIncidenciaAsync(IncidenciaDTO data)
        {
            Incidencia incidencia = new Incidencia
            {
                Titulo = data.Titulo,
                Descripcion = data.Descripcion,
                IdCategoriga = data.IdCategoria,
                IdNivelSeveridad = data.IdNivelSeveridad,
                FechaRegistro = DateTime.Now,
                IdEstado = 1,
                Bitacora = new List<Bitacora>
                {
                    new Bitacora { IdEstado  = 1, IdUsuario = data.IdUsuario }
                }
            };

            await _incidenciaRepository.AddAsync(incidencia);
            await _incidenciaRepository.SaveChangesAsync();

            return incidencia;
        }
    }
}
