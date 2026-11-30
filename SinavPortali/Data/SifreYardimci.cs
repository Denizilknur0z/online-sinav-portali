using System.Security.Cryptography;

namespace SinavPortali.Data
{
    // Şifreleri hash'leyen küçük yardımcı sınıf (şifre veritabanına düz metin yazılmaz).
    public static class SifreYardimci
    {
        // "tuz:hash" biçiminde metin üretir
        public static string HashOlustur(string sifre)
        {
            byte[] tuz = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, 10000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(tuz) + ":" + Convert.ToBase64String(hash);
        }

        // Girilen şifre, kayıtlı hash ile uyuşuyor mu?
        public static bool Dogrula(string sifre, string kayitliHash)
        {
            string[] parcalar = kayitliHash.Split(':');
            byte[] tuz = Convert.FromBase64String(parcalar[0]);
            byte[] beklenen = Convert.FromBase64String(parcalar[1]);
            byte[] hesaplanan = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, 10000, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(beklenen, hesaplanan);
        }
    }
}
