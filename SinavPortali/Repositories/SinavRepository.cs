using Microsoft.EntityFrameworkCore;
using SinavPortali.Data;
using SinavPortali.Models;

namespace SinavPortali.Repositories
{
    // Sinav tablosu ile ilgili tüm veritabanı işlemleri burada toplanır.
    public class SinavRepository : ISinavRepository
    {
        private readonly UygulamaDbContext _db;

        // Dependency Injection: DbContext otomatik olarak buraya verilir
        public SinavRepository(UygulamaDbContext db)
        {
            _db = db;
        }

        public List<Sinav> TumunuGetir()
        {
            // Include: soru sayısını göstermek için sınavın sorularını da getirir
            return _db.Sinavlar.Include(s => s.Sorular).OrderByDescending(s => s.Id).ToList();
        }

        public List<Sinav> SonSinavlariGetir(int adet)
        {
            return _db.Sinavlar.Include(s => s.Sorular).OrderByDescending(s => s.Id).Take(adet).ToList();
        }

        public Sinav IdyeGoreGetir(int id)
        {
            return _db.Sinavlar.FirstOrDefault(s => s.Id == id);
        }

        public void Ekle(Sinav sinav)
        {
            _db.Sinavlar.Add(sinav);
            _db.SaveChanges();   // Değişiklikleri veritabanına yazar
        }

        public void Guncelle(Sinav sinav)
        {
            _db.Sinavlar.Update(sinav);
            _db.SaveChanges();
        }

        public void Sil(Sinav sinav)
        {
            _db.Sinavlar.Remove(sinav);
            _db.SaveChanges();
        }

        public int Say()
        {
            return _db.Sinavlar.Count();
        }

        public int AktifSay()
        {
            return _db.Sinavlar.Count(s => s.AktifMi);
        }
    }
}
