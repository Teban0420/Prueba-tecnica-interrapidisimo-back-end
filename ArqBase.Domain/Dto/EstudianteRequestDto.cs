using Microsoft.AspNetCore.Http;

namespace ArqBase.Domain.Dto
{
    public class EstudianteRequestDto
    {        
        public int? Est_Id { get; set; }
        public string Nombre { get; set; } = String.Empty;
        public string Apellido { get; set; } = String.Empty;
        public string Correo { get; set; } = String.Empty;
        public string Cedula { get; set; } = String.Empty;
        public string Telefono { get; set; } = String.Empty;
        public string Password { get; set; } = String.Empty;
        public string Direccion { get; set; } = String.Empty;
    }
}
