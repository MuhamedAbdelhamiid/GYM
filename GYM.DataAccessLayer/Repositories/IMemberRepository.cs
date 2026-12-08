using GYM.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GYM.DataAccessLayer.Repositories
{
    public interface IMemberRepository
    {
        Task AddAsync(Member member);   
        Task<IEnumerable<Member>> GetAllAsync();
        Task<Member?> GetByIdAsync(int id);
        void Update(Member member);
        void Remove(Member member);
    }
}
