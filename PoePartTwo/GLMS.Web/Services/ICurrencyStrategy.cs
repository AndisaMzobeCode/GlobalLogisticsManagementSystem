namespace GLMS.Web.Services
{
    public interface ICurrencyStrategy
    {
        Task<decimal> GetUsdToZarRateAsync();
    }
}