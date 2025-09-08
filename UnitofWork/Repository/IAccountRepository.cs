using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitofWork.Model;
using UnitofWork.Data;

namespace UnitofWork.Repository
{
    

    public interface IAccountRepository
    {
        void Add(Account entity);
        void Update(Account entity);
        Account? GetById(int id);
        IEnumerable<Account> GetAll();
    }

}
