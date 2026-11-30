using System.ComponentModel.DataAnnotations;

namespace SinavPortali.ViewModels
{
    // Soru ekleme / düzenleme formu
    public class SoruViewModel
    {
        public int Id { get; set; }
        public int SinavId { get; set; }
        public string SinavBaslik { get; set; }      // Sadece ekranda göstermek için

        [Required(ErrorMessage = "Soru metni zorunludur.")]
        [StringLength(500, ErrorMessage = "Soru en fazla 500 karakter olabilir.")]
        [Display(Name = "Soru Metni")]
        public string Metin { get; set; }

        [Required(ErrorMessage = "A seçeneği zorunludur.")]
        [StringLength(200)]
        [Display(Name = "A Seçeneği")]
        public string SecenekA { get; set; }

        [Required(ErrorMessage = "B seçeneği zorunludur.")]
        [StringLength(200)]
        [Display(Name = "B Seçeneği")]
        public string SecenekB { get; set; }

        [Required(ErrorMessage = "C seçeneği zorunludur.")]
        [StringLength(200)]
        [Display(Name = "C Seçeneği")]
        public string SecenekC { get; set; }

        [Required(ErrorMessage = "D seçeneği zorunludur.")]
        [StringLength(200)]
        [Display(Name = "D Seçeneği")]
        public string SecenekD { get; set; }

        [Required(ErrorMessage = "Doğru cevabı seçiniz.")]
        [RegularExpression("^[ABCD]$", ErrorMessage = "Doğru cevap A, B, C veya D olmalıdır.")]
        [Display(Name = "Doğru Cevap")]
        public string DogruSecenek { get; set; }
    }
}
