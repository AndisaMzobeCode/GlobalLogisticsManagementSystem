using GLMS.Web.Services;
using GLMS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Web.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ApiService _api;

        public HomeController(ApiService api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var clients   = await _api.GetClientsAsync();
            var contracts = await _api.GetContractsAsync();
            var requests  = await _api.GetServiceRequestsAsync();

            var vm = new DashboardViewModel
            {
                TotalClients   = clients.Count,
                TotalContracts = contracts.Count,
                TotalRequests  = requests.Count,

                ContractsByStatus = contracts
                    .GroupBy(c => c.Status.ToString())
                    .Select(g => new ChartData { Label = g.Key, Value = g.Count() })
                    .ToList(),

                RequestsByStatus = requests
                    .GroupBy(r => r.Status.ToString())
                    .Select(g => new ChartData { Label = g.Key, Value = g.Count() })
                    .ToList()
            };

            return View(vm);
        }
    }
}