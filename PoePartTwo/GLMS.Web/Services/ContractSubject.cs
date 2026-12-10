using GLMS.Web.Models;

namespace GLMS.Web.Services
{
    public class ContractSubject
    {
        private readonly List<IContractObserver> _observers = new();

        public void Attach(IContractObserver observer)
        {
            _observers.Add(observer);
        }

        public void Notify(Contract contract)
        {
            foreach (var observer in _observers)
            {
                observer.Update(contract);
            }
        }
    }
}