using GLMS.Web.Models;

namespace GLMS.Web.Services
{
    public class ContractValidationService
    {
        public void ValidateContractForRequest(Contract contract)
        {
            if (contract.Status == ContractStatus.Expired ||
                contract.Status == ContractStatus.OnHold)
            {
                throw new Exception("Cannot create request for expired or on-hold contract.");
            }
        }
    }
}