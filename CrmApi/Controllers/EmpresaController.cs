using Microsoft.AspNetCore.Mvc;
using CrmApi.Models;
using CrmApi.Services.Interfaces;

namespace CrmApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaServices _empresaServices;

        public EmpresaController(IEmpresaServices empresaServices)
        {
            _empresaServices = empresaServices;
        }

        [HttpGet]
        public ActionResult<List<Empresa>> GetAll()
        {
            return Ok(_empresaServices.ObtenerTodas());
        }

        [HttpGet("{id}")]
        public ActionResult<Empresa> GetById(int id)
        {
            var empresa = _empresaServices.ObtenerPorId(id);
            if (empresa == null) return NotFound();
            return Ok(empresa);
        }

        [HttpPost]
        public ActionResult<Empresa> Create(Empresa empresa)
        {
            var creada = _empresaServices.AgregarEmpresa(empresa);
            return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Empresa empresa)
        {
            if (id != empresa.Id) return BadRequest();
            _empresaServices.ActualizarEmpresa(empresa);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _empresaServices.EliminarEmpresa(id);
            return NoContent();
        }
    }
}
