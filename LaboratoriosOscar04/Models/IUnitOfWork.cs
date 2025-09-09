using System;

namespace LaboratoriosOscar04.Models
{
    public interface IUnitOfWork : IDisposable
    {
        IClienteRepository Clientes { get; }
        int SaveChanges();
    }
}
