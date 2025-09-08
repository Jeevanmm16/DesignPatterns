using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitOfWorkDemo.Models;

namespace UnitOfWorkDemo.Repo
{
    public interface IOrderRepository
    {
        void Add(Order order);

        Order? GetById(int id);
    }
}
