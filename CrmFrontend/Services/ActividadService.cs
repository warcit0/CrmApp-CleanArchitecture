using System.Net.Http.Json;
using CrmFrontend.Models;

namespace CrmFrontend.Services;

public class ActividadService : IActividadService
{
    private readonly HttpClient _http;

    public ActividadService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ServiceResult<List<Actividad>>> GetAllAsync()
    {
        try
        {
            var list = await _http.GetFromJsonAsync<List<Actividad>>("Actividad");
            return ServiceResult<List<Actividad>>.Ok(list ?? []);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<Actividad>>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<List<Actividad>>> GetByContactoAsync(int contactoId)
    {
        try
        {
            var list = await _http.GetFromJsonAsync<List<Actividad>>($"Actividad/contacto/{contactoId}");
            return ServiceResult<List<Actividad>>.Ok(list ?? []);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<Actividad>>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<Actividad>> CreateAsync(Actividad actividad)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("Actividad", actividad);
            if (response.IsSuccessStatusCode)
            {
                var created = await response.Content.ReadFromJsonAsync<Actividad>();
                return ServiceResult<Actividad>.Ok(created!);
            }
            return ServiceResult<Actividad>.Fail(await response.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return ServiceResult<Actividad>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> UpdateAsync(int id, Actividad actividad)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"Actividad/{id}", actividad);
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
            var response = await _http.DeleteAsync($"Actividad/{id}");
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
