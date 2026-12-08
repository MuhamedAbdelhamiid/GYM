using System;
using System.Collections.Generic;
using System.Text;

namespace GYM.DataAccessLayer.UnitOfWork
{
    public interface IUnitOfWork
    {
        Task<bool> SaveChangesAsync();
    }
}
