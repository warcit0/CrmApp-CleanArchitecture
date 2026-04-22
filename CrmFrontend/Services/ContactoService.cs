using System.Net.Http.Json;
using CrmFrontend.Models;

namespace CrmFrontend.Services;

public class ContactoService : IContactoService
{
    private readonly HttpClient _http;

    public ContactoService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ServiceResult<List<Contacto>>> GetAllAsync()
    {
        try
        {
            var list = await _http.GetFromJsonAsync<List<Contacto>>("Contacto");
            return ServiceResult<List<Contacto>>.Ok(list ?? []);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<Contacto>>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<Contacto?>> GetByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"Contacto/{id}");
            if (response.IsSuccessStatusCode)
            {
                var contacto = await response.Content.ReadFromJsonAsync<Contacto>();
                return ServiceResult<Contacto?>.Ok(contacto);
            }
            return ServiceResult<Contacto?>.Fail(response.StatusCode.ToString());
        }
        catch (Exception ex)
        {
            return ServiceResult<Contacto?>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<List<Contacto>>> GetByEmpresaAsync(int empresaId)
    {
        try
        {
            var list = await _http.GetFromJsonAsync<List<Contacto>>($"Contacto/empresa/{empresaId}");
            return ServiceResult<List<Contacto>>.Ok(list ?? []);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<Contacto>>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<Contacto>> CreateAsync(Contacto contacto)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("Contacto", contacto);
            if (response.IsSuccessStatusCode)
            {
                var created = await response.Content.ReadFromJsonAsync<Contacto>();
                return ServiceResult<Contacto>.Ok(created!);
            }
            return ServiceResult<Contacto>.Fail(await response.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return ServiceResult<Contacto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> UpdateAsync(int id, Contacto contacto)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"Contacto/{id}", contacto);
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
            var response = await _http.DeleteAsync($"Contacto/{id}");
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
