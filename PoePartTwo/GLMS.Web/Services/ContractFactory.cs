using GLMS.Web.Models;

namespace GLMS.Web.Services
{
    public class ContractFactory : IContractFactory
    {
        public Contract CreateContract(string serviceLevel)
        {
            return new Contract
            {
                ServiceLevel = serviceLevel,
                Status = ContractStatus.Draft
            };
        }
    }
}