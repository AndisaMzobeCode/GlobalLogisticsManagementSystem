namespace GLMS.Web.Services
{
    public class CurrencyService
    {
        private ICurrencyStrategy _strategy;

        public CurrencyService(ICurrencyStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(ICurrencyStrategy strategy)
        {
            _strategy = strategy;
        }

        public Task<decimal> GetRateAsync()
        {
            return _strategy.GetUsdToZarRateAsync();
        }
    }
}