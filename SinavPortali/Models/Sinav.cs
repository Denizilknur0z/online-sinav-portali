namespace SinavPortali.Models
{
    // Sinav tablosu: yöneticinin oluşturduğu sınavlar.
    public class Sinav
    {
        public int Id { get; set; }                  // Primary Key
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public int SureDakika { get; set; }          // Sınav süresi (dakika)
        public bool AktifMi { get; set; }            // AJAX ile değiştirilen alan
        public DateTime OlusturmaTarihi { get; set; }

        // Bir sınavın birden çok sorusu olur (1-N ilişki)
        public List<Soru> Sorular { get; set; } = new List<Soru>();
    }
}
