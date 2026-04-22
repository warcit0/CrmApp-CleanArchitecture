using CrmFrontend.Models;

namespace CrmFrontend.Services;

public interface IActividadService
{
    Task<ServiceResult<List<Actividad>>> GetAllAsync();
    Task<ServiceResult<List<Actividad>>> GetByContactoAsync(int contactoId);
    Task<ServiceResult<Actividad>> CreateAsync(Actividad actividad);
    Task<ServiceResult<bool>> UpdateAsync(int id, Actividad actividad);
    Task<ServiceResult<bool>> DeleteAsync(int id);
}
