using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinavPortali.Repositories;
using SinavPortali.ViewModels;

namespace SinavPortali.Controllers
{
    // [Authorize]: giriş yapmayan kullanıcı bu sayfayı göremez
    [Authorize]
    public class PanelController : Controller
    {
        private readonly ISinavRepository _sinavRepo;
        private readonly ISoruRepository _soruRepo;

        public PanelController(ISinavRepository sinavRepo, ISoruRepository soruRepo)
        {
            _sinavRepo = sinavRepo;
            _soruRepo = soruRepo;
        }

        // Dashboard: veritabanından istatistikleri toplar
        public IActionResult Index()
        {
            var model = new DashboardViewModel();
            model.ToplamSinav = _sinavRepo.Say();
            model.AktifSinav = _sinavRepo.AktifSay();
            model.PasifSinav = model.ToplamSinav - model.AktifSinav;
            model.ToplamSoru = _soruRepo.Say();
            model.SonSinavlar = _sinavRepo.SonSinavlariGetir(5);
            return View(model);
        }
    }
}
