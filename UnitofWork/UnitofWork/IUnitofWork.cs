using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitofWork.Repository;
using UnitofWork.Model;


namespace UnitofWork.UnitofWork
{

    public interface IUnitOfWork : IDisposable
    {
        IAccountRepository Accounts { get; }

        int Save(); // just one commit point
    }


}
