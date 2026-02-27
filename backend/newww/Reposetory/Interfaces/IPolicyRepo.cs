using newww.Models;

namespace newww.Reposetory.Interfaces
{
    public interface IPolicyRepo
    {
        Task<IEnumerable<Policie>> GetPoliciesAsync();
        Task<Policie> GetOnePolicyAsync(int id);
    }
}
