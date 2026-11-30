namespace SinavPortali.Models
{
    // Yönetici tablosu: sisteme giriş yapabilen yöneticiyi temsil eder.
    public class Yonetici
    {
        public int Id { get; set; }                  // Primary Key (birincil anahtar)
        public string KullaniciAdi { get; set; }
        public string SifreHash { get; set; }        // Şifre düz metin değil, hash olarak saklanır
        public string AdSoyad { get; set; }
    }
}
