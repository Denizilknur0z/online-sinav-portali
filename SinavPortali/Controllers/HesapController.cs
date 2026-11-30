using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinavPortali.Data;
using SinavPortali.Repositories;
using SinavPortali.ViewModels;

namespace SinavPortali.Controllers
{
    // Giriş ve çıkış işlemleri
    public class HesapController : Controller
    {
        private readonly IYoneticiRepository _yoneticiRepo;

        public HesapController(IYoneticiRepository yoneticiRepo)
        {
            _yoneticiRepo = yoneticiRepo;
        }

        // GET: giriş formunu gösterir
        [HttpGet]
        public IActionResult Giris()
        {
            return View(new GirisViewModel());
        }

        // POST: form gönderilince çalışır
        [HttpPost]
        public async Task<IActionResult> Giris(GirisViewModel model)
        {
            // ModelState: formdaki doğrulama kuralları (Required vb.) sağlandı mı?
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var yonetici = _yoneticiRepo.KullaniciAdinaGoreGetir(model.KullaniciAdi);
            if (yonetici == null || !SifreYardimci.Dogrula(model.Sifre, yonetici.SifreHash))
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            // Kullanıcı bilgilerini (claim) hazırla ve cookie oluştur
            var claimler = new List<Claim>
            {
                new Claim(ClaimTypes.Name, yonetici.KullaniciAdi),
                new Claim("AdSoyad", yonetici.AdSoyad)
            };
            var kimlik = new ClaimsIdentity(claimler, "YoneticiCerez");
            await HttpContext.SignInAsync("YoneticiCerez", new ClaimsPrincipal(kimlik));

            return RedirectToAction("Index", "Panel");
        }

        // Çıkış: cookie silinir
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync("YoneticiCerez");
            return RedirectToAction("Giris");
        }
    }
}
