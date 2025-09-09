using System;

namespace LaboratoriosOscar04.Models
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TiendaDbContext _context;
        private IClienteRepository _clienteRepository;

        public UnitOfWork(TiendaDbContext context)
        {
            _context = context;
        }

        public IClienteRepository Clientes
        {
            get
            {
                if (_clienteRepository == null)
                {
                    _clienteRepository = new ClienteRepository(_context);
                }
                return _clienteRepository;
            }
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
