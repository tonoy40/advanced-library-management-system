using System.ComponentModel.DataAnnotations;

namespace ALMS.Web.Models.Identity
{
    public class MemberProfile
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string MembershipNumber { get; set; } = string.Empty;

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        public DateTime MembershipStartDate { get; set; } = DateTime.UtcNow;

        public DateTime MembershipExpiryDate { get; set; } = DateTime.UtcNow.AddYears(1);

        public int BorrowingLimit { get; set; } = 5;
    }
}