using GYM.DataAccessLayer.Data.Contexts;
using GYM.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GYM.DataAccessLayer.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly AppDbContext _dbContext;

        public MemberRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Member member)
        => await _dbContext.Set<Member>().AddAsync(member);

        public async Task<IEnumerable<Member>> GetAllAsync()
        => await _dbContext.Set<Member>().ToListAsync();

        public async Task<Member?> GetByIdAsync(int id)
        => await _dbContext.Set<Member>().FindAsync(id);

        public void Remove(Member member)
        => _dbContext.Set<Member>().Remove(member);

        public void Update(Member member)
        => _dbContext.Set<Member>().Update(member);
    }
}
