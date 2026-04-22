
namespace CrmApi.Models
{       
public class Empresa
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Industria { get; set; } = "";  // Tecnología, Retail, Salud...
    public string Direccion { get; set; } = "";
}

}