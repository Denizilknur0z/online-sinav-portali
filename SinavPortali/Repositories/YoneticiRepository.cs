using SinavPortali.Data;
using SinavPortali.Models;

namespace SinavPortali.Repositories
{
    // Yonetici tablosu ile ilgili veritabanı işlemleri.
    public class YoneticiRepository : IYoneticiRepository
    {
        private readonly UygulamaDbContext _db;

        public YoneticiRepository(UygulamaDbContext db)
        {
            _db = db;
        }

        public Yonetici KullaniciAdinaGoreGetir(string kullaniciAdi)
        {
            return _db.Yoneticiler.FirstOrDefault(y => y.KullaniciAdi == kullaniciAdi);
        }
    }
}
