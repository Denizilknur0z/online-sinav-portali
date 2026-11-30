using SinavPortali.Models;

namespace SinavPortali.Repositories
{
    // Interface: sınıfın hangi metotlara sahip olması gerektiğini söyleyen sözleşme.
    public interface ISinavRepository
    {
        List<Sinav> TumunuGetir();
        List<Sinav> SonSinavlariGetir(int adet);
        Sinav IdyeGoreGetir(int id);
        void Ekle(Sinav sinav);
        void Guncelle(Sinav sinav);
        void Sil(Sinav sinav);
        int Say();
        int AktifSay();
    }
}
