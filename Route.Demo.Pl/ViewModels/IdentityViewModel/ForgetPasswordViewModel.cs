using System.ComponentModel.DataAnnotations;

namespace Route.Demo.Pl.ViewModels.IdentityViewModel
{
    public class ForgetPasswordViewModel
    {
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage ="Email Can't Be Empty")]
        public string Email { get; set; }
    }
}
