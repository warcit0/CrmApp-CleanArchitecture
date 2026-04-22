using CrmApi.Models;
using CrmApi.Services.Interfaces;
using CrmApi.Data;




namespace CrmApi.Services.Implementations
{

public class ActividadServices : IActividadServices
{
    private readonly CrmDbContext _context;

    public ActividadServices(CrmDbContext context)
    {
        _context = context;
    }

    public List<Actividad> ObtenerTodas()
    {
        return _context.Actividades.ToList();
    }

    public List<Actividad> ObtenerActividadesPorContacto(int contactoId)
    {
        return _context.Actividades.Where(a => a.ContactoId == contactoId).ToList();
    }

    public Actividad AgregarActividad(Actividad nuevaActividad)
    {
        _context.Actividades.Add(nuevaActividad);
        _context.SaveChanges();
        return nuevaActividad;
    }

    public void CrearActividad(Actividad actividad)
    {
        _context.Actividades.Add(actividad);
        _context.SaveChanges();
    }

    public void EliminarActividad(int id)
    {
        var actividad = _context.Actividades.Find(id);
        if (actividad != null)
        {
            _context.Actividades.Remove(actividad);
            _context.SaveChanges();
        }
    }

    public void ActualizarActividad(Actividad actividad)
    {
        _context.Actividades.Update(actividad);
        _context.SaveChanges();
    }

}
}