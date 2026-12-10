using GLMS.Api.Models;

namespace GLMS.Api.Interfaces
{
    public interface IContractRepository
    {
        Task<IEnumerable<Contract>> GetAllAsync();

        Task<Contract?> GetByIdAsync(int id);

        Task AddAsync(Contract contract);

        Task SaveAsync();
    }
}