using SinavPortali.Models;

namespace SinavPortali.ViewModels
{
    // Kontrol panelindeki istatistikler
    public class DashboardViewModel
    {
        public int ToplamSinav { get; set; }
        public int AktifSinav { get; set; }
        public int PasifSinav { get; set; }
        public int ToplamSoru { get; set; }
        public List<Sinav> SonSinavlar { get; set; }
    }
}
