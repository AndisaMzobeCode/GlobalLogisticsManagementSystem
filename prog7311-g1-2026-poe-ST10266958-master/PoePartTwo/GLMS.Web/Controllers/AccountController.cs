using Firebase.Auth;
using Firebase.Auth.Providers;
using GLMS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            try
            {
                var firebaseApiKey = _configuration["Firebase:ApiKey"];

                var config = new FirebaseAuthConfig
                {
                    ApiKey = firebaseApiKey,
                    AuthDomain = "glms-1e045.firebaseapp.com", 
                    Providers = new FirebaseAuthProvider[]
                    {
                        new EmailProvider()
                    }
                }; 

                var client = new FirebaseAuthClient(config);

                var result = await client.SignInWithEmailAndPasswordAsync(
                    model.Email, model.Password);

                HttpContext.Session.SetString("User", model.Email);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}