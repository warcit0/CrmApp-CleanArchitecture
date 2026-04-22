using CrmApi.Models;
using CrmApi.Services.Interfaces;
using CrmApi.Data;

namespace CrmApi.Services.Implementations
{
    public class ContactoServices : IContactoServices
    {
        private readonly CrmDbContext _context;

        public ContactoServices(CrmDbContext context)
        {
            _context = context;
        }

        public List<Contacto> ObtenerTodos()
        {
            return _context.Contactos.ToList();
        }

        public List<Contacto> ObtenerPorEmpresa(int empresaId)
        {
            return _context.Contactos.Where(c => c.EmpresaId == empresaId).ToList();
        }

        public Contacto? ObtenerPorId(int id)
        {
            return _context.Contactos.Find(id);
        }

        public Contacto AgregarContacto(Contacto contacto)
        {
            _context.Contactos.Add(contacto);
            _context.SaveChanges();
            return contacto;
        }

        public void ActualizarContacto(Contacto contacto)
        {
            _context.Contactos.Update(contacto);
            _context.SaveChanges();
        }

        public void EliminarContacto(int id)
        {
            var contacto = _context.Contactos.Find(id);
            if (contacto != null)
            {
                _context.Contactos.Remove(contacto);
                _context.SaveChanges();
            }
        }
    }
}
