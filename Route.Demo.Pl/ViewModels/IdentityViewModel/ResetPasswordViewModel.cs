using System.ComponentModel.DataAnnotations;

namespace Route.Demo.Pl.ViewModels.IdentityViewModel
{
    public class ResetPasswordViewModel
    {

        [Required(ErrorMessage ="Enter PAssword")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Required(ErrorMessage = "Enter PAssword")]
        [Compare(nameof(Password))]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
