using CorrectionTodo.Models;
using CorrectionTodo.ViewModels.Login;

namespace CorrectionTodo.Mappers
{
    public class LoginMapper
    {
        public Login ToEntity(LoginVm vm) { 
            Login entity = new Login();
            entity.Email = vm.Email;
            entity.Password = vm.Password;
            return entity;
        }

        public Login SignUpToEntity(SignUpVm vm)
        {
            Login entity = new Login();
            entity.Email = vm.Email;
            entity.Password = vm.Password;
            return entity;
        }
    }
}
