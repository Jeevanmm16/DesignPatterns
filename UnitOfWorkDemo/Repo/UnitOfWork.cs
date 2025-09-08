using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitOfWorkDemo.Data;
using UnitOfWorkDemo.Models;

namespace UnitOfWorkDemo.Repo
{
   
        public class UnitOfWork : IUnitOfWork
        {
            private readonly AppDbContext _db;

            private IDbContextTransaction? _txn;

            public IOrderRepository Orders { get; }

            public IOrderItemRepository OrderItems { get; }

            public UnitOfWork(AppDbContext db, IOrderRepository orders, IOrderItemRepository orderItems)
            {
                _db = db;
                Orders = orders;
                OrderItems = orderItems;
            }

            public void Begin()
            {
                if (_txn == null)
                {
                    _txn = _db.Database.BeginTransaction();
                }
            }

            public void Commit()
            {
                if (_txn != null)
                {
                    _txn.Commit();
                    _txn.Dispose();
                    _txn = null;
                }
            }

            public void Rollback()
            {
                if (_txn != null)
                {
                    _txn.Rollback();
                    _txn.Dispose();
                    _txn = null;
                }
            }

            public int SaveChanges()
            {
                return _db.SaveChanges();
            }

            public void Dispose()
            {
                if (_txn != null)
                {
                    _txn.Dispose();
                    _txn = null;
                }

                _db.Dispose();
            }
        }
    
}
