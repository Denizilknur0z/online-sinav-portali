using System.ComponentModel.DataAnnotations;

namespace SinavPortali.ViewModels
{
    // Sınav ekleme / düzenleme formu
    public class SinavViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir.")]
        [Display(Name = "Sınav Başlığı")]
        public string Baslik { get; set; }

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; }

        [Required(ErrorMessage = "Süre zorunludur.")]
        [Range(1, 300, ErrorMessage = "Süre 1 ile 300 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (dakika)")]
        public int SureDakika { get; set; }

        [Display(Name = "Aktif")]
        public bool AktifMi { get; set; }
    }
}
