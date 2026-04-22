using CrmApi.Models;

namespace CrmApi.Services.Interfaces

{
    public interface IActividadServices
    {
        List<Actividad> ObtenerTodas();
        List<Actividad> ObtenerActividadesPorContacto(int contactoId);
        Actividad AgregarActividad(Actividad nuevaActividad);
        void CrearActividad(Actividad actividad);
        void EliminarActividad(int id);
        void ActualizarActividad(Actividad actividad);
        
    }
}