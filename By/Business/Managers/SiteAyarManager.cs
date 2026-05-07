using By.Entities.Ayarlar;

namespace By.Business.Managers;
public class SiteAyarManager {
    public SiteAyarModel SiteAyari { get; set; }
    public SiteAyarManager(SiteAyarModel siteAyari) {
        SiteAyari = siteAyari;
    }
}
