using CrmApi.Models;
using CrmApi.Services.Interfaces;
using CrmApi.Data;

namespace CrmApi.Services.Implementations
{
    public class EmpresaServices : IEmpresaServices
    {
        private readonly CrmDbContext _context;

        public EmpresaServices(CrmDbContext context)
        {
            _context = context;
        }

        public List<Empresa> ObtenerTodas()
        {
            return _context.Empresas.ToList();
        }

        public Empresa? ObtenerPorId(int id)
        {
            return _context.Empresas.Find(id);
        }

        public Empresa AgregarEmpresa(Empresa empresa)
        {
            _context.Empresas.Add(empresa);
            _context.SaveChanges();
            return empresa;
        }

        public void ActualizarEmpresa(Empresa empresa)
        {
            _context.Empresas.Update(empresa);
            _context.SaveChanges();
        }

        public void EliminarEmpresa(int id)
        {
            var empresa = _context.Empresas.Find(id);
            if (empresa != null)
            {
                _context.Empresas.Remove(empresa);
                _context.SaveChanges();
            }
        }
    }
}
