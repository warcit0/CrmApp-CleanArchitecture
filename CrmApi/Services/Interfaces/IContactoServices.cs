using CrmApi.Models;

namespace CrmApi.Services.Interfaces
{
    public interface IContactoServices
    {
        List<Contacto> ObtenerTodos();
        List<Contacto> ObtenerPorEmpresa(int empresaId);
        Contacto? ObtenerPorId(int id);
        Contacto AgregarContacto(Contacto contacto);
        void ActualizarContacto(Contacto contacto);
        void EliminarContacto(int id);
    }
}
