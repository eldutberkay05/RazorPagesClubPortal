using System.ComponentModel.DataAnnotations;
using RazorClubPortal.Pages.Club;

namespace RazorClubPortal.Pages.Members
{
    public class member
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public int ClubId { get; set; }

        public club? Club { get; set; }
    }
}
