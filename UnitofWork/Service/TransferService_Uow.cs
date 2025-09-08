using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitofWork.UnitofWork;

namespace UnitofWork.Service
{
    public class TransferService_Uow
    {
        private readonly IUnitOfWork _uow;
        public TransferService_Uow(IUnitOfWork uow) { _uow = uow; }

        // One Save (EF ensures atomicity)
        public void Transfer_OneSave(int fromId, int toId, double amount)
        {
            var from = _uow.Accounts.GetById(fromId)!;
            var to = _uow.Accounts.GetById(toId)!;

            if (from.Balance < amount) throw new InvalidOperationException("Insufficient funds");

            from.Balance -= amount;
            to.Balance += amount;

            _uow.Save(); // one transaction
        }

        
       
    }

}
