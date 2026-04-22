using CrmApi.Models;

namespace CrmApi.Services.Interfaces
{
    public interface IEmpresaServices
    {
        List<Empresa> ObtenerTodas();
        Empresa? ObtenerPorId(int id);
        Empresa AgregarEmpresa(Empresa empresa);
        void ActualizarEmpresa(Empresa empresa);
        void EliminarEmpresa(int id);
    }
}
