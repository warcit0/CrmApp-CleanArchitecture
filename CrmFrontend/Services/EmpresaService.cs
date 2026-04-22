using System.Net.Http.Json;
using CrmFrontend.Models;

namespace CrmFrontend.Services;

public class EmpresaService : IEmpresaService
{
    private readonly HttpClient _http;

    public EmpresaService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ServiceResult<List<Empresa>>> GetAllAsync()
    {
        try
        {
            var list = await _http.GetFromJsonAsync<List<Empresa>>("Empresa");
            return ServiceResult<List<Empresa>>.Ok(list ?? []);
        }
        catch (HttpRequestException ex)
        {
            return ServiceResult<List<Empresa>>.Fail(ex.Message);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<Empresa>>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<Empresa?>> GetByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"Empresa/{id}");
            if (response.IsSuccessStatusCode)
            {
                var empresa = await response.Content.ReadFromJsonAsync<Empresa>();
                return ServiceResult<Empresa?>.Ok(empresa);
            }
            return ServiceResult<Empresa?>.Fail(response.StatusCode.ToString());
        }
        catch (Exception ex)
        {
            return ServiceResult<Empresa?>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<Empresa>> CreateAsync(Empresa empresa)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("Empresa", empresa);
            if (response.IsSuccessStatusCode)
            {
                var created = await response.Content.ReadFromJsonAsync<Empresa>();
                return ServiceResult<Empresa>.Ok(created!);
            }
            return ServiceResult<Empresa>.Fail(await response.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return ServiceResult<Empresa>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> UpdateAsync(int id, Empresa empresa)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"Empresa/{id}", empresa);
            return response.IsSuccessStatusCode
                ? ServiceResult<bool>.Ok(true)
                : ServiceResult<bool>.Fail(await response.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"Empresa/{id}");
            return response.IsSuccessStatusCode
                ? ServiceResult<bool>.Ok(true)
                : ServiceResult<bool>.Fail(await response.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }
}
