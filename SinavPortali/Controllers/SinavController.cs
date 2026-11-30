using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinavPortali.Models;
using SinavPortali.Repositories;
using SinavPortali.ViewModels;

namespace SinavPortali.Controllers
{
    [Authorize]
    public class SinavController : Controller
    {
        private readonly ISinavRepository _sinavRepo;

        public SinavController(ISinavRepository sinavRepo)
        {
            _sinavRepo = sinavRepo;
        }

        // Listeleme (CRUD - Read)
        public IActionResult Index()
        {
            return View(_sinavRepo.TumunuGetir());
        }

        // Ekleme formunu göster
        [HttpGet]
        public IActionResult Ekle()
        {
            return View(new SinavViewModel { SureDakika = 30, AktifMi = true });
        }

        // Ekleme formu gönderildi (CRUD - Create)
        [HttpPost]
        public IActionResult Ekle(SinavViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sinav = new Sinav();
            sinav.Baslik = model.Baslik;
            sinav.Aciklama = model.Aciklama;
            sinav.SureDakika = model.SureDakika;
            sinav.AktifMi = model.AktifMi;
            sinav.OlusturmaTarihi = DateTime.Now;
            _sinavRepo.Ekle(sinav);

            TempData["Mesaj"] = "Sınav eklendi.";
            return RedirectToAction("Index");
        }

        // Düzenleme formunu göster
        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var sinav = _sinavRepo.IdyeGoreGetir(id);
            if (sinav == null)
            {
                return NotFound();
            }

            var model = new SinavViewModel();
            model.Id = sinav.Id;
            model.Baslik = sinav.Baslik;
            model.Aciklama = sinav.Aciklama;
            model.SureDakika = sinav.SureDakika;
            model.AktifMi = sinav.AktifMi;
            return View(model);
        }

        // Düzenleme formu gönderildi (CRUD - Update)
        [HttpPost]
        public IActionResult Duzenle(SinavViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sinav = _sinavRepo.IdyeGoreGetir(model.Id);
            if (sinav == null)
            {
                return NotFound();
            }

            sinav.Baslik = model.Baslik;
            sinav.Aciklama = model.Aciklama;
            sinav.SureDakika = model.SureDakika;
            sinav.AktifMi = model.AktifMi;
            _sinavRepo.Guncelle(sinav);

            TempData["Mesaj"] = "Sınav güncellendi.";
            return RedirectToAction("Index");
        }

        // Silme (CRUD - Delete)
        [HttpPost]
        public IActionResult Sil(int id)
        {
            var sinav = _sinavRepo.IdyeGoreGetir(id);
            if (sinav != null)
            {
                _sinavRepo.Sil(sinav);
                TempData["Mesaj"] = "Sınav silindi.";
            }
            return RedirectToAction("Index");
        }

        // AJAX: sayfa yenilenmeden sınavı aktif/pasif yapar, sonucu JSON olarak döner
        [HttpPost]
        public IActionResult AktifPasifYap(int id)
        {
            var sinav = _sinavRepo.IdyeGoreGetir(id);
            if (sinav == null)
            {
                return NotFound();
            }

            sinav.AktifMi = !sinav.AktifMi;   // true ise false, false ise true yap
            _sinavRepo.Guncelle(sinav);

            return Json(new { aktifMi = sinav.AktifMi });
        }
    }
}
