using Microsoft.AspNetCore.Mvc;
using CrmApi.Models;
using CrmApi.Services.Interfaces;

namespace CrmApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactoController : ControllerBase
    {
        private readonly IContactoServices _contactoServices;

        public ContactoController(IContactoServices contactoServices)
        {
            _contactoServices = contactoServices;
        }

        [HttpGet]
        public ActionResult<List<Contacto>> GetAll()
        {
            return Ok(_contactoServices.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public ActionResult<Contacto> GetById(int id)
        {
            var contacto = _contactoServices.ObtenerPorId(id);
            if (contacto == null) return NotFound();
            return Ok(contacto);
        }

        [HttpGet("empresa/{empresaId}")]
        public ActionResult<List<Contacto>> GetByEmpresa(int empresaId)
        {
            return Ok(_contactoServices.ObtenerPorEmpresa(empresaId));
        }

        [HttpPost]
        public ActionResult<Contacto> Create(Contacto contacto)
        {
            var creado = _contactoServices.AgregarContacto(contacto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Contacto contacto)
        {
            if (id != contacto.Id) return BadRequest();
            _contactoServices.ActualizarContacto(contacto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _contactoServices.EliminarContacto(id);
            return NoContent();
        }
    }
}
