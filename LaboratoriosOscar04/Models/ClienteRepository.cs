using System.Collections.Generic;
using System.Linq;

namespace LaboratoriosOscar04.Models
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly TiendaDbContext _context;

        public ClienteRepository(TiendaDbContext context)
        {
            _context = context;
        }

        public Cliente GetById(int id)
        {
            return _context.Clientes.Find(id);
        }

        public IEnumerable<Cliente> GetAll()
        {
            return _context.Clientes.ToList();
        }

        public void Add(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
        }

        public void Update(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
        }

        public void Delete(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
            }
        }
    }
}
