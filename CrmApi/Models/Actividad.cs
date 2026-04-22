using System;

namespace CrmApi.Models
{
public class Actividad
{
    public int Id { get; set; }
    public int ContactoId { get; set; }  // FK
    public string Tipo { get; set; } = "";  // Llamada, Email, Reunión
    public string Notas { get; set; } = "";
    public DateTime Fecha { get; set; }
}

}