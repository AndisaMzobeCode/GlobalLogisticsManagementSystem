using GLMS.Web.Models;
using GLMS.Web.Services;
using GLMS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMS.Web.Controllers
{
    public class ServiceRequestsController : BaseController
    {
        private readonly ApiService _api;
        private readonly CurrencyService _currencyService;
        private readonly ContractSubject _contractSubject;
        private readonly IContractObserver _contractObserver;

        public ServiceRequestsController(
            ApiService api,
            CurrencyService currencyService,
            ContractSubject contractSubject,
            IContractObserver contractObserver)
        {
            _api = api;
            _currencyService = currencyService;
            _contractSubject = contractSubject;
            _contractObserver = contractObserver;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _api.GetServiceRequestsAsync();
            return View(requests);
        }

        public async Task<IActionResult> Create()
        {
            var contracts = await _api.GetContractsAsync(status: "Active");

            ViewBag.ContractId = new SelectList(
                contracts.Select(c => new
                {
                    Id = c.Id,
                    Display = $"Contract #{c.Id} - {c.Client?.Name}"
                }),
                "Id", "Display");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ServiceRequestCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var allContracts = await _api.GetContractsAsync(status: "Active");
                ViewBag.ContractId = new SelectList(
                    allContracts.Select(c => new
                    {
                        Id = c.Id,
                        Display = $"Contract #{c.Id} - {c.Client?.Name}"
                    }),
                    "Id", "Display");
                return View(vm);
            }

            
            var contractDto = await _api.GetContractByIdAsync(vm.ContractId);
            if (contractDto == null)
                return NotFound();

            
            var contract = new Contract
            {
                Id = contractDto.Id,
                ClientId = contractDto.ClientId,
                StartDate = contractDto.StartDate,
                EndDate = contractDto.EndDate,
                ServiceLevel = contractDto.ServiceLevel ?? "",
                SignedAgreementPath = contractDto.SignedAgreementPath,
                Status = contractDto.Status
            };

            
            _contractSubject.Attach(_contractObserver);
            _contractSubject.Notify(contract);

            var rate = await _currencyService.GetRateAsync();

            var requestPayload = new
            {
                contractId = vm.ContractId,
                description = vm.Description,
                costUSD = vm.CostUSD,
                costZAR = vm.CostUSD * rate,
                status = vm.Status,
            };

            var response = await _api.CreateServiceRequestAsync(requestPayload);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"API Error {response.StatusCode}: {error}");

                var allContracts = await _api.GetContractsAsync(status: "Active");
                ViewBag.ContractId = new SelectList(
                    allContracts.Select(c => new
                    {
                        Id = c.Id,
                        Display = $"Contract #{c.Id} - {c.Client?.Name}"
                    }),
                    "Id", "Display");
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}