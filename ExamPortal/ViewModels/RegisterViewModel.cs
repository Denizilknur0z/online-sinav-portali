using System.ComponentModel.DataAnnotations;

namespace ExamPortal.ViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "Ad soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Öğrenci numarası")]
        [Required(ErrorMessage = "Öğrenci numarası giriniz!")]
        public string StudentNumber { get; set; }

        [Display(Name = "Kullanıcı adı")]
        [Required(ErrorMessage = "Kullanıcı adı giriniz!")]
        public string UserName { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre giriniz!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Şifre tekrar")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Şifreler aynı değil!")]
        public string ConfirmPassword { get; set; }
    }
}
