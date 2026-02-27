using newww.DTOs;
using newww.Reposetory.Interfaces;

namespace newww.Services.Interfaces
{
    public interface IPolicyService
    {
        Task<IEnumerable<PolicyDto>> GetAllPolicyAsync();
        Task<PolicyDto> GetPolicyByIdAsync(int id);
    }
}
