using System.ComponentModel.DataAnnotations;

namespace CorrectionTodo.ViewModels.Login
{
    public class SignUpVm
    {
        [Required]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
