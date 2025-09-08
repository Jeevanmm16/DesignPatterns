using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitOfWorkDemo.Repo
{
    public interface IUnitOfWork : IDisposable
    {
        IOrderRepository Orders { get; }

        IOrderItemRepository OrderItems { get; }

        void Begin();

        void Commit();

        void Rollback();

        int SaveChanges();
    }
}
