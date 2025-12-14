using CorrectionTodo.Services;
using CorrectionTodo.ViewModels.Login;
using Microsoft.AspNetCore.Mvc;

namespace CorrectionTodo.Controllers
{
    public class LoginController : Controller
    {
        ILoginService loginService;

        public LoginController (ILoginService loginService)
        {
            this.loginService = loginService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginVm vm)
        {
            if (!ModelState.IsValid) { 
                return View();
            }
            IActionResult result = loginService.Login(vm, HttpContext);

            return result;
        }

        public IActionResult SignUp() { 
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(SignUpVm vm) {
            if (!ModelState.IsValid)
            {
                return View();
            }
            IActionResult result = loginService.SignUp(vm, HttpContext);

            return result;

        }
    }
}
