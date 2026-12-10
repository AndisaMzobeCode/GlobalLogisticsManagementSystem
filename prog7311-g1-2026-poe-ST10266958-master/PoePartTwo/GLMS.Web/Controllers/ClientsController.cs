using GLMS.Web.Models;
using GLMS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Web.Controllers
{
    public class ClientsController : BaseController
    {
        private readonly ApiService _api;

        public ClientsController(ApiService api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var clients = await _api.GetClientsAsync();
            return View(clients);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Client client)
        {
            if (!ModelState.IsValid)
                return View(client);

            await _api.CreateClientAsync(client);
            return RedirectToAction(nameof(Index));
        }
    }
}