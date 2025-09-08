using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using UnitofWork.Data;
using UnitofWork.Model;
using UnitofWork.Repository;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _ctx;
    private readonly DbSet<Account> _set;

    public AccountRepository(AppDbContext ctx)
    {
        _ctx = ctx;
        _set = _ctx.Accounts; // directly tied to Account entity
    }

    public void Add(Account entity)
    {
        _set.Add(entity);
    }

    public void Update(Account entity)
    {
        _set.Update(entity);
    }

    public Account? GetById(int id)
    {
        return _set.Find(id);
    }

    public IEnumerable<Account> GetAll()
    {
        return _set.ToList();
    }
}
