using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Without_Unit.Repository;

namespace Without_Unit.Service
{
    public class TransferService
    {
        private readonly AccountRepository repository;

        public TransferService(AccountRepository Repository)
        {
            repository = Repository;
        }
        public void AllData()
        {
            var account = repository.GetAll();
            foreach (var item in account)
            {
                Console.WriteLine(item.Id + " " + item.Name + " " + item.Balance);
            }
        }
        public void Transfer(int fromId, int toId, double amount, bool forceFailAfterDebit)
        {
            var from = repository.getBy(fromId);
            var to = repository.getBy(toId);
            if (from.Balance < amount)
            {
                throw new InvalidOperationException("Insufficient funds");
            }
            from.Balance -= amount;
            repository.Update(from);

            // simulate crash before credit
            if (forceFailAfterDebit)
            {
                throw new InvalidOperationException("Failure after debit!");
            }
            to.Balance += amount;
            repository.Update(to);



        }
    }
}
