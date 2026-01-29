using AutoMapper;
using PruebaTecnica.Core.DTO;

namespace PruebaTecnica.Api.Models.Profiles
{
    public class IncidenciaProfile : Profile
    {
        public IncidenciaProfile()
        {
            CreateMap<IncidenciaInput, IncidenciaDTO>();
        }
    }
}
