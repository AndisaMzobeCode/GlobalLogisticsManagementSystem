using GLMS.Web.Models;

namespace GLMS.Web.Services
{
    public interface IContractFactory
    {
        Contract CreateContract(string serviceLevel);
    }
}