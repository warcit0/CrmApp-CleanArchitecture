using CrmFrontend.Models;

namespace CrmFrontend.Services;

public interface IContactoService
{
    Task<ServiceResult<List<Contacto>>> GetAllAsync();
    Task<ServiceResult<Contacto?>> GetByIdAsync(int id);
    Task<ServiceResult<List<Contacto>>> GetByEmpresaAsync(int empresaId);
    Task<ServiceResult<Contacto>> CreateAsync(Contacto contacto);
    Task<ServiceResult<bool>> UpdateAsync(int id, Contacto contacto);
    Task<ServiceResult<bool>> DeleteAsync(int id);
}
