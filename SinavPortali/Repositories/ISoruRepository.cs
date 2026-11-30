using SinavPortali.Models;

namespace SinavPortali.Repositories
{
    public interface ISoruRepository
    {
        List<Soru> SinavaGoreGetir(int sinavId);
        Soru IdyeGoreGetir(int id);
        void Ekle(Soru soru);
        void Guncelle(Soru soru);
        void Sil(Soru soru);
        int Say();
    }
}
