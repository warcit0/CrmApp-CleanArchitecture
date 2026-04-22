
namespace CrmApi.Models
{
    public class Contacto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Cargo { get; set; } = "";
        public int EmpresaId { get; set; }  // FK
        public bool Activo { get; set; } = true;
        public string Status { get; set; } = "Nuevo"; // Nuevo, Contactado, Negociación, Ganado, Perdido
    }

}
