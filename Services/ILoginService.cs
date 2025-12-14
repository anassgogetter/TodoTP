using CorrectionTodo.ViewModels.Login;
using Microsoft.AspNetCore.Mvc;

namespace CorrectionTodo.Services
{
    public interface ILoginService
    {
        IActionResult Login(LoginVm vm , HttpContext context);
        IActionResult SignUp(SignUpVm vm , HttpContext context);
    }
}
