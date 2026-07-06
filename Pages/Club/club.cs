using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using RazorClubPortal.Pages.Members;

namespace RazorClubPortal.Pages.Club
{
    public class club
    {
        public int Id { get; set; }

        [Required]
        public string ClubName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public ICollection<member>? Members { get; set; }
    }
}
