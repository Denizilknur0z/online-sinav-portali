namespace SinavPortali.Models
{
    // Soru tablosu: çoktan seçmeli sorular. 4 seçenek aynı satırda tutulur (tablo sayısını azaltmak için).
    public class Soru
    {
        public int Id { get; set; }                  // Primary Key
        public int SinavId { get; set; }             // Foreign Key (yabancı anahtar) -> Sinav.Id
        public Sinav Sinav { get; set; }             // Navigation property: sorunun ait olduğu sınav

        public string Metin { get; set; }
        public string SecenekA { get; set; }
        public string SecenekB { get; set; }
        public string SecenekC { get; set; }
        public string SecenekD { get; set; }
        public string DogruSecenek { get; set; }     // "A", "B", "C" veya "D"
    }
}
