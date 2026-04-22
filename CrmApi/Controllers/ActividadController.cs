using Microsoft.AspNetCore.Mvc;
using CrmApi.Models;
using CrmApi.Services.Interfaces;

namespace CrmApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActividadController : ControllerBase
    {
        private readonly IActividadServices _actividadServices;

        public ActividadController(IActividadServices actividadServices)
        {
            _actividadServices = actividadServices;
        }

        [HttpGet]
        public ActionResult<List<Actividad>> GetAll()
        {
            return Ok(_actividadServices.ObtenerTodas());
        }

        [HttpGet("contacto/{contactoId}")]
        public ActionResult<List<Actividad>> GetByContacto(int contactoId)
        {
            return Ok(_actividadServices.ObtenerActividadesPorContacto(contactoId));
        }

        [HttpPost]
        public ActionResult<Actividad> Create(Actividad actividad)
        {
            var creada = _actividadServices.AgregarActividad(actividad);
            return CreatedAtAction(nameof(GetByContacto), new { contactoId = creada.ContactoId }, creada);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Actividad actividad)
        {
            if (id != actividad.Id) return BadRequest();
            _actividadServices.ActualizarActividad(actividad);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _actividadServices.EliminarActividad(id);
            return NoContent();
        }
    }
}
