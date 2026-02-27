using newww.DTOs;
using newww.Reposetory.Interfaces;
using newww.Services.Interfaces;

namespace newww.Services
{
    public class PolicyService(IPolicyRepo _repository) : IPolicyService
    {
        public async Task<IEnumerable<PolicyDto>> GetAllPolicyAsync()
        {
            var data = await _repository.GetPoliciesAsync();

            return data.Select(x => new PolicyDto
            {
                Id = x.Id,
                Name = x.Name,
                MinDailyHours = x.MinDailyHours,
            });
        }

        public async Task<PolicyDto> GetPolicyByIdAsync(int id)
        {
            var data = await _repository.GetOnePolicyAsync(id);
            return new PolicyDto
            {
                Id = id,
                Name = data.Name,
                MinDailyHours = data.MinDailyHours,
            };
        }
    }
}
