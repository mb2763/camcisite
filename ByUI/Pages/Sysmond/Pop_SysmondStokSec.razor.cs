using By.Business.Managers;
using By.Business.Plasiyer;
using By.Entities.Sysmond;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace ByUI.Pages.Sysmond {
    public partial class Pop_SysmondStokSec {

        [Inject] IStokService StokSrv { get; set; }

        public async Task ShowForm() {
            AcilisBitti = false;
            ShowPopup = true;
            Ara = "";
            await Task.Delay(200);
            AcilisBitti = true;
            StateHasChanged();
            }

        // Local FaturaRaporDB üzerinden Stok+StokFiyat+StokMiktar JOIN ile arama.
        // PlasiyerWebConnect Mikro'dan veriyi local'e aktarır, burada da local'den okunur.
        private async Task BaglaData() {
            await BaglaDataLocal();
            }

        private async Task BaglaDataLocal() {
            LoadPanelGoster = true;
            StateHasChanged();
            try {
                var list = await StokSrv.AraSysmondList(Ara, limit: 200);

                if (!string.IsNullOrWhiteSpace(CariFiltrele)) {
                    list = list.Where(x => x.STOK_KODU != null &&
                                          x.STOK_KODU.Contains(CariFiltrele, StringComparison.OrdinalIgnoreCase))
                               .ToList();
                    }

                hareketList = list;
                kayitSayisi = hareketList.Count;
                }
            catch (Exception ex) {
                MesajHataToast("Stok yüklenemedi: " + ex.Message);
                }
            finally {
                IsLoaded = false;
                LoadPanelGoster = false;
                StateHasChanged();
                }
            }

        // ── YORUM: API yöntemi — Sysmond/StokFiyatGorListZipli endpoint ──────────
        /*
        private async Task BaglaDataApi() {
            LoadPanelGoster = true;
            Dictionary<string, object> prm = new();
            prm.Add("perGuid", Guid.Empty);
            prm.Add("TumunuGetir", true);
            var rs = await ApiSrv.GetDataListZip<SysmondStokFiyatGor>("Sysmond/StokFiyatGorListZipli", prm);
            if (!rs.Success) {
                MesajHataToast(rs.Message);
                LoadPanelGoster = false;
                return;
                }
            hareketList = rs.Data.ToList();
            if (!string.IsNullOrEmpty(CariFiltrele)) {
                hareketList = hareketList
                    .Where(x => x.STOK_KODU != null && x.STOK_KODU.Contains(CariFiltrele))
                    .ToList();
                }
            kayitSayisi = hareketList.Count;
            IsLoaded = false;
            LoadPanelGoster = false;
            StateHasChanged();
            }
        */

        // ── Barkod arama ─────────────────────────────────────────────────────────

        // Local DB'den barkod araması
        async void BarkoddanBul(string barkod) {
            // Önce yüklü listede ara
            if (hareketList != null && hareketList.Count > 0) {
                var fnd = hareketList.Find(c => c.BARKODU == barkod.Trim());
                if (fnd != null) { ModelSec(fnd); return; }
                }

            // Listede yoksa local DB'den sorgula
            try {
                var stok = await StokSrv.BarkoddanBulSysmond(barkod.Trim());
                if (stok == null) {
                    MesajBilgiToast(barkod + " — Barkod bulunamadı.");
                    return;
                    }
                ModelSec(stok);
                }
            catch (Exception ex) {
                MesajHataToast("Barkod arama hatası: " + ex.Message);
                }
            }

        // YORUM: API barkod araması
        /*
        async void BarkoddanBulApi(string barkod) {
            string sql = SysmondStokFiyatGor.GetSelectSql($" and BARKODU='{barkod.Trim()}' ");
            var rs = await ApiDb.GetDbDataFirst<SysmondStokFiyatGor>(sql);
            if (rs.IsError) { MesajHataToast(rs.Message); return; }
            if (rs.Data == null) { MesajBilgiToast(barkod + " — Barkod bulunamadı."); return; }
            ModelSec(rs.Data);
            }
        */

        // ── Grid ve UI event'leri ─────────────────────────────────────────────────

        private void Grid_FocusedRowChanged(GridFocusedRowChangedEventArgs e) {
            if (e.DataItem != null) aktifModel = (SysmondStokFiyatGor)e.DataItem;
            }

        private async void BtnAra_Click() => await BaglaData();

        private async void BtnBarkod_Click() => await frmBarkod.ShowForm();

        private async void TxtAra_KeyDown(KeyboardEventArgs e) {
            if (e.Key == "Enter" || e.Key == "F2" || e.Key == "NumpadEnter")
                await BaglaData();
            }

        private void Grid_RowClick(GridRowClickEventArgs e) => Row_Click();
        private void Grid_CustomizeElement(GridCustomizeElementEventArgs e) { }
        private void Grid_RowDoubleClick(GridRowClickEventArgs e) { }

        #region Sabit çift-tık simülasyonu
        DateTime? sonClick = null;
        TimeSpan? msec;
        double? fark = 0;
        private void Row_Click() {
            if (sonClick != null) {
                msec = DateTime.Now - sonClick;
                fark = msec?.TotalMilliseconds;
                sonClick = DateTime.Now;
                if (fark > 100 && fark < 700) ModelSec();
                }
            else sonClick = DateTime.Now;
            }
        #endregion

        private bool disposedValue;
        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) { hareketList?.Clear(); hareketList = new(); }
                disposedValue = true;
                }
            }
        }
    }
