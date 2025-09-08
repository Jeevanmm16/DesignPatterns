using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Without_Unit.Data;
using Without_Unit.Model;

namespace Without_Unit.Repository
{
    public class AccountRepository
    {
        private readonly AppDbContext context;
        public AccountRepository(AppDbContext Context)
        {
            context = Context;
        }
        public List<Account> GetAll()
        {
            var account=context.accounts.ToList();
            return account;
        }
        public Account getBy(int id)
        {
            return context.accounts.Find(id);  
        }
        public void Update(Account account)
        {
            context.accounts.Update(account);
            context.SaveChanges(); //Early saving to the database 
        }
    }
}
