using GLMS.Web.Models;

namespace GLMS.Web.Services
{
    public class ContractObserver : IContractObserver
    {
        private readonly ContractValidationService _validationService;

        public ContractObserver(ContractValidationService validationService)
        {
            _validationService = validationService;
        }

        public void Update(Contract contract)
        {
            
            _validationService.ValidateContractForRequest(contract);
        }
    }
}