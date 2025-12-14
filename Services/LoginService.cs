using CorrectionTodo.Mappers;
using CorrectionTodo.Models;
using CorrectionTodo.ViewModels.Login;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CorrectionTodo.Services
{
    public class LoginService : ILoginService
    {
        LoginMapper _mapper;

        public LoginService(LoginMapper mapper)
        {
            _mapper = mapper;
        }

        public IActionResult Login(LoginVm vm, HttpContext context)
        {
            Login userToCheck = _mapper.ToEntity(vm);

            string data = context.Session.GetString("Users");
            if (string.IsNullOrEmpty(data))
            {
                return new RedirectToActionResult("Index", "Login", null);
            }

            List<Login> users = JsonSerializer.Deserialize<List<Login>>(data);

            bool exists = users.Any(u =>
                u.Email == userToCheck.Email &&
                u.Password == userToCheck.Password
            );

            if (exists)
            {
                return new RedirectToActionResult("Index", "Todos", null);
            }

            return new RedirectToActionResult("Index", "Login", null);
        }


        public IActionResult SignUp(SignUpVm vm, HttpContext context)
        {
            Login newUser = _mapper.SignUpToEntity(vm);

            List<Login> users = new();

            string data = context.Session.GetString("Users");
            if (!string.IsNullOrEmpty(data))
                users = JsonSerializer.Deserialize<List<Login>>(data);

            users.Add(newUser);

            string json = JsonSerializer.Serialize(users);
            context.Session.SetString("Users", json);

            return new RedirectToActionResult("Index", "Todos", null);
        }
    }
}
