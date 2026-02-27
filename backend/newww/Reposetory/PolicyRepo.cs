using Microsoft.EntityFrameworkCore;
using newww.Data;
using newww.Models;
using newww.Reposetory.Interfaces;

namespace newww.Reposetory
{
    public class PolicyRepo(AppDbContext _context) : IPolicyRepo
    {
        public async Task<IEnumerable<Policie>> GetPoliciesAsync()
            => await _context.Policies
                .ToListAsync();

        public async Task<Policie> GetOnePolicyAsync(int id)
            => await _context.Policies
                .FirstOrDefaultAsync(p => p.Id == id);
    }
}
