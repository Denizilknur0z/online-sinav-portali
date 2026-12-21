using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Models
{
    public class Exam
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık giriniz!")]
        [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir!")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir!")]
        public string Description { get; set; }

        [Display(Name = "Süre (dakika)")]
        [Range(1, 300, ErrorMessage = "Süre 1 ile 300 dakika arasında olmalıdır!")]
        public int DurationMinutes { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        // Bir sınavın birden çok sorusu olur (1-N)
        public List<Question> Questions { get; set; }
    }
}
