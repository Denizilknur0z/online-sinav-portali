using Microsoft.AspNetCore.Identity;

namespace ExamPortal.Models
{
    // Extends Identity's built-in user with full name, student number and an active flag
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string StudentNumber { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
