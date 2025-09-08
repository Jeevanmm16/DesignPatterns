using UnitofWork.Repository;
using UnitofWork.Data;


namespace UnitofWork.UnitofWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _ctx;

        public IAccountRepository Accounts { get; }

        public UnitOfWork(AppDbContext ctx)
        {
            _ctx = ctx;
            Accounts = new AccountRepository(_ctx);
        }

        public int Save()
        {
            return _ctx.SaveChanges();  // EF Core ensures atomicity inside one SaveChanges()
        }

        public void Dispose()
        {
            _ctx.Dispose();
        }
    }


}
