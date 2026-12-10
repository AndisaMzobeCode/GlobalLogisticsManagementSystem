using GLMS.Web.Models;
using GLMS.Web.Services;
using GLMS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMS.Web.Controllers
{
    public class ContractsController : BaseController
    {
        private readonly ApiService _api;
        private readonly FileService _fileService;
        private readonly IWebHostEnvironment _environment;
        private readonly IContractFactory _contractFactory;

        public ContractsController(
            ApiService api,
            FileService fileService,
            IWebHostEnvironment environment,
            IContractFactory contractFactory)
        {
            _api = api;
            _fileService = fileService;
            _environment = environment;
            _contractFactory = contractFactory;
        }

        public async Task<IActionResult> Index(
            ContractStatus? status,
            DateTime? startDate,
            DateTime? endDate)
        {
            var contracts = await _api.GetContractsAsync(status?.ToString());

            if (startDate.HasValue)
                contracts = contracts.Where(c => c.StartDate >= startDate).ToList();

            if (endDate.HasValue)
                contracts = contracts.Where(c => c.EndDate <= endDate).ToList();

            return View(contracts);
        }

        public async Task<IActionResult> Create()
        {
            var clients = await _api.GetClientsAsync();
            ViewBag.ClientId = new SelectList(clients, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ContractCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var clients = await _api.GetClientsAsync();
                ViewBag.ClientId = new SelectList(clients, "Id", "Name");
                return View(vm);
            }

            var contract = _contractFactory.CreateContract(vm.ServiceLevel);

            contract.ClientId = vm.ClientId;
            contract.StartDate = vm.StartDate;
            contract.EndDate = vm.EndDate;
            contract.Status = vm.Status;

            if (vm.SignedAgreement != null)
            {
                contract.SignedAgreementPath =
                    await _fileService.SavePdfAsync(
                        vm.SignedAgreement,
                        _environment.WebRootPath);
            }

            await _api.CreateContractAsync(contract);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            await _api.UpdateContractStatusAsync(id, status);
            return RedirectToAction(nameof(Index));
        }
    }
}