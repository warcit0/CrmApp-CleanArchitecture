namespace CrmFrontend.Models;

public class Actividad
{
    public int Id { get; set; }
    public int ContactoId { get; set; }
    public string Tipo { get; set; } = "";
    public string Notas { get; set; } = "";
    public DateTime Fecha { get; set; }
}
