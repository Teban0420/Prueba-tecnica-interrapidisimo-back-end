

namespace ArqBase.Domain.Entities
{
    public class Estudiante 
    {
        public int Est_Id { get; set; }
        public string Nombre { get; set; } = string.Empty;        
        public string Apellido { get; set; } = string.Empty;        
        public string Cedula { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;       
        public string Direccion { get; set; } = string.Empty;        
        public string Correo { get; set; } = string.Empty;             
        public bool Activo { get; set; }                
        public DateTime FechaCreacion { get; set; }
        public string Password { get; set; } = string.Empty;
        public ICollection<Registro> Registros { get; set; } = new List<Registro>();

    }
}
