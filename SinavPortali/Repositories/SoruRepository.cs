using SinavPortali.Data;
using SinavPortali.Models;

namespace SinavPortali.Repositories
{
    // Soru tablosu ile ilgili veritabanı işlemleri.
    public class SoruRepository : ISoruRepository
    {
        private readonly UygulamaDbContext _db;

        public SoruRepository(UygulamaDbContext db)
        {
            _db = db;
        }

        public List<Soru> SinavaGoreGetir(int sinavId)
        {
            return _db.Sorular.Where(s => s.SinavId == sinavId).OrderBy(s => s.Id).ToList();
        }

        public Soru IdyeGoreGetir(int id)
        {
            return _db.Sorular.FirstOrDefault(s => s.Id == id);
        }

        public void Ekle(Soru soru)
        {
            _db.Sorular.Add(soru);
            _db.SaveChanges();
        }

        public void Guncelle(Soru soru)
        {
            _db.Sorular.Update(soru);
            _db.SaveChanges();
        }

        public void Sil(Soru soru)
        {
            _db.Sorular.Remove(soru);
            _db.SaveChanges();
        }

        public int Say()
        {
            return _db.Sorular.Count();
        }
    }
}
