using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Account
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email address!")]
        public string Email { get; set; } = default!;
    }
}
