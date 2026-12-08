using GYM.DataAccessLayer.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace GYM.DataAccessLayer.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;

        public UnitOfWork(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> SaveChangesAsync()
        => await _dbContext.SaveChangesAsync() > 0;
    }
}
