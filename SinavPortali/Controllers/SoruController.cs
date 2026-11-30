using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinavPortali.Models;
using SinavPortali.Repositories;
using SinavPortali.ViewModels;

namespace SinavPortali.Controllers
{
    [Authorize]
    public class SoruController : Controller
    {
        private readonly ISinavRepository _sinavRepo;
        private readonly ISoruRepository _soruRepo;

        public SoruController(ISinavRepository sinavRepo, ISoruRepository soruRepo)
        {
            _sinavRepo = sinavRepo;
            _soruRepo = soruRepo;
        }

        // Bir sınavın sorularını listeler. id = sınav numarası
        public IActionResult Index(int id)
        {
            var sinav = _sinavRepo.IdyeGoreGetir(id);
            if (sinav == null)
            {
                return NotFound();
            }

            ViewBag.Sinav = sinav;
            return View(_soruRepo.SinavaGoreGetir(id));
        }

        // Soru ekleme formu. id = sınav numarası
        [HttpGet]
        public IActionResult Ekle(int id)
        {
            var sinav = _sinavRepo.IdyeGoreGetir(id);
            if (sinav == null)
            {
                return NotFound();
            }

            return View(new SoruViewModel { SinavId = sinav.Id, SinavBaslik = sinav.Baslik });
        }

        [HttpPost]
        public IActionResult Ekle(SoruViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var soru = new Soru();
            soru.SinavId = model.SinavId;
            soru.Metin = model.Metin;
            soru.SecenekA = model.SecenekA;
            soru.SecenekB = model.SecenekB;
            soru.SecenekC = model.SecenekC;
            soru.SecenekD = model.SecenekD;
            soru.DogruSecenek = model.DogruSecenek;
            _soruRepo.Ekle(soru);

            TempData["Mesaj"] = "Soru eklendi.";
            return RedirectToAction("Index", new { id = model.SinavId });
        }

        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var soru = _soruRepo.IdyeGoreGetir(id);
            if (soru == null)
            {
                return NotFound();
            }

            var model = new SoruViewModel();
            model.Id = soru.Id;
            model.SinavId = soru.SinavId;
            model.SinavBaslik = _sinavRepo.IdyeGoreGetir(soru.SinavId).Baslik;
            model.Metin = soru.Metin;
            model.SecenekA = soru.SecenekA;
            model.SecenekB = soru.SecenekB;
            model.SecenekC = soru.SecenekC;
            model.SecenekD = soru.SecenekD;
            model.DogruSecenek = soru.DogruSecenek;
            return View(model);
        }

        [HttpPost]
        public IActionResult Duzenle(SoruViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var soru = _soruRepo.IdyeGoreGetir(model.Id);
            if (soru == null)
            {
                return NotFound();
            }

            soru.Metin = model.Metin;
            soru.SecenekA = model.SecenekA;
            soru.SecenekB = model.SecenekB;
            soru.SecenekC = model.SecenekC;
            soru.SecenekD = model.SecenekD;
            soru.DogruSecenek = model.DogruSecenek;
            _soruRepo.Guncelle(soru);

            TempData["Mesaj"] = "Soru güncellendi.";
            return RedirectToAction("Index", new { id = soru.SinavId });
        }

        [HttpPost]
        public IActionResult Sil(int id)
        {
            var soru = _soruRepo.IdyeGoreGetir(id);
            if (soru == null)
            {
                return NotFound();
            }

            int sinavId = soru.SinavId;
            _soruRepo.Sil(soru);

            TempData["Mesaj"] = "Soru silindi.";
            return RedirectToAction("Index", new { id = sinavId });
        }
    }
}
