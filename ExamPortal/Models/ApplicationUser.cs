using Microsoft.AspNetCore.Identity;

namespace ExamPortal.Models
{
    // Identity'nin hazır kullanıcı sınıfına ad soyad ve öğrenci numarası ekledik
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string StudentNumber { get; set; }
    }
}
