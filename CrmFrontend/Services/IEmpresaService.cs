using CrmFrontend.Models;

namespace CrmFrontend.Services;

public interface IEmpresaService
{
    Task<ServiceResult<List<Empresa>>> GetAllAsync();
    Task<ServiceResult<Empresa?>> GetByIdAsync(int id);
    Task<ServiceResult<Empresa>> CreateAsync(Empresa empresa);
    Task<ServiceResult<bool>> UpdateAsync(int id, Empresa empresa);
    Task<ServiceResult<bool>> DeleteAsync(int id);
}
