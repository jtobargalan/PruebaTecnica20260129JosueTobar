namespace PruebaTecnica.Api.Models
{
    public class IncidenciaInput
    {
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public int IdCategoria { get; set; }
        public int IdNivelSeveridad { get; set; }
        public string IdUsuario { get; set; }
    }
}
