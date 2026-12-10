using GLMS.Api.Models;

namespace GLMS.Api.Interfaces
{
    public interface IServiceRequestRepository
    {
        Task<IEnumerable<ServiceRequest>> GetAllAsync();
        Task<ServiceRequest?> GetByIdAsync(int id);
        Task<IEnumerable<ServiceRequest>> GetByContractIdAsync(int contractId);
        Task AddAsync(ServiceRequest request);
        Task SaveAsync();
    }
}