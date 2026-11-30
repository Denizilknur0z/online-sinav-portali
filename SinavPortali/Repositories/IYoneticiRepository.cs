using SinavPortali.Models;

namespace SinavPortali.Repositories
{
    public interface IYoneticiRepository
    {
        Yonetici KullaniciAdinaGoreGetir(string kullaniciAdi);
    }
}
