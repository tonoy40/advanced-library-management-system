using System.ComponentModel.DataAnnotations;

namespace ALMS.Web.ViewModels.Account
{
    public class ChangeAccountStatusViewModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public bool IsActive { get; set; }

        [Required(ErrorMessage = "A reason is required.")]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;
    }
}