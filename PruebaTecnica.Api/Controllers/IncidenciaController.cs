using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Core.DTO;
using PruebaTecnica.Core.Services;

namespace PruebaTecnica.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidenciaController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IIncidenciaService _incidenciaService;
        public IncidenciaController(IMapper mapper, IIncidenciaService incidenciaService)
        {
            _mapper = mapper;
            _incidenciaService = incidenciaService;
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] IncidenciaInput dto)
        {
            IncidenciaDTO incidencia = _mapper.Map<IncidenciaDTO>(dto);
            return Ok(await _incidenciaService.AddIncidenciaAsync(incidencia));
        }
    }
}
