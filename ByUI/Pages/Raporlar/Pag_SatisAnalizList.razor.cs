
using By.Entities.Sysmond;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using By.Entities.Fatura;
using By.Entities.Raporlar;
using By.Entities.Geneller;
using Microsoft.IdentityModel.Tokens;
namespace ByUI.Pages.Raporlar {
    public partial class Pag_SatisAnalizList {

        private async Task BaglaData() {

            string where = "";
            if (!string.IsNullOrEmpty(secilenDepo)) {
                where += $" and SUBE='{secilenDepo}' ";
                }
            if (!string.IsNullOrEmpty(secilenGrup)) {
                where += $" and ANA_GRUP_ADI='{secilenGrup}' ";
                }
            if (!string.IsNullOrEmpty(secilenFirma)) {
                where += $" and Firma='{secilenFirma}' ";
                }
            if (!string.IsNullOrEmpty(secilenOzel2)) {
                where += $" and OzelKod2='{secilenOzel2}' ";
                }
            if (!string.IsNullOrEmpty(secilenOzel3)) {
                where += $" and OzelKod3='{secilenOzel3}' ";
                }
            if (!string.IsNullOrEmpty(secilenOzel9)) {
                where += $" and OzelKod9='{secilenOzel9}' ";
                }
            if (!string.IsNullOrEmpty(secilenOzel10)) {
                where += $" and OzelKod10='{secilenOzel10}' ";
                }
            string sql = "";
            if (!string.IsNullOrEmpty(secilenDepo)) {
                sql = $@" SELECT * FROM dbo.GetSatisAnalizSubeli('@bastarihi','@bitistarihi','{secilenDepo}' ) WHERE 1=1 {where}";
                } else {
                sql = $@"select * from dbo.GetSatisAnaliz('@bastarihi','@bitistarihi') WHERE 1=1 and MIKTAR<>0  {where}";
                }


            sql = sql.Replace("@bastarihi", Tarih1.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            sql = sql.Replace("@bitistarihi", Tarih2.Value.ToString("yyyy-MM-dd HH:mm:ss"));

            LoadPanelGoster = true;
      
            var rs = await ApiDb.GetDbDataListZip<SysmondFaturaStokModel>(sql);
            if (!rs.Success) {
                MesajHataToast(rs.Message);
                LoadPanelGoster = false;
                return;
            }
          
            hareketList?.Clear();
            hareketList = null;
            RamTemizle(this);
            hareketList = rs.Data.ToList();
            kayitSayisi = hareketList.Count;
            foreach (var item in hareketList) {
               
                item.FIYAT = item.TUTAR / item.MIKTAR;
                item.KAR = (item.FIYAT - item.SONALISFIYAT) * item.MIKTAR;
               ToplamTutar += item.TUTAR.Value;
                Maliyet += item.SONALISFIYAT==null?0: item.SONALISFIYAT.Value * item.MIKTAR.Value;
                }
            Kar= ToplamTutar-Maliyet;
            ToplamTutar=Math.Round(ToplamTutar,2);
            Maliyet = Math.Round(Maliyet, 2);
            Kar=Math.Round(Kar, 2);
            await Task.Delay(100);
         
            LoadPanelGoster = false;
            this.StateHasChanged();
        }
        private async Task BaglaDepo() {
            string sql = SysmondDepoModel.GetSelectSql();           
            var rs = await ApiDb.GetDbDataListZip<SysmondDepoModel>(sql);
            if (!rs.Success) {
                MesajHataToast(rs.Message);             
                return;
                }
            depolar?.Clear();
            depolar = null;
            RamTemizle(this);
            depolar = rs.Data.ToList();    
            await Task.Delay(100);
            }

        private async Task BaglaFirma() {
            string sql = SysmondStokFirmaModel.GetSelectSql();
            var rs = await ApiDb.GetDbDataListZip<SysmondStokFirmaModel>(sql);
            if (!rs.Success) {
                MesajHataToast(rs.Message);
                          return;
                }
            firmalar?.Clear();
            firmalar = null;
            RamTemizle(this);
            firmalar = rs.Data.ToList();
            await Task.Delay(100);
            }

        private async Task BaglaKategori() {
            string sql = SysmondStokKategoriModel.GetSelectSql();
            var rs = await ApiDb.GetDbDataListZip<SysmondStokKategoriModel>(sql);
            if (!rs.Success) {
                MesajHataToast(rs.Message);           
                return;
                }
            gruplar?.Clear();
            gruplar = null;
            RamTemizle(this);
            gruplar = rs.Data.ToList();
            await Task.Delay(100);
            }

        private async Task BaglaOzelKod2() {
            string sql = SysmondStokOzelKodModel.GetSelectOzelKod2Sql();
            var rs = await ApiDb.GetDbDataListZip<SysmondStokOzelKodModel>(sql);
            if (!rs.Success) {
                MesajHataToast(rs.Message);            
                return;
                }
            ozelKod2?.Clear();
            ozelKod2 = null;
            RamTemizle(this);
            ozelKod2 = rs.Data.ToList();
            await Task.Delay(100);
            }

        private async Task BaglaOzelKod3() {
            string sql = SysmondStokOzelKodModel.GetSelectOzelKod3Sql();
            var rs = await ApiDb.GetDbDataListZip<SysmondStokOzelKodModel>(sql);
            if (!rs.Success) {
                MesajHataToast(rs.Message);            
                return;
                }
            ozelKod3?.Clear();
            ozelKod3 = null;
            RamTemizle(this);
            ozelKod3 = rs.Data.ToList();
            await Task.Delay(100);
            }

        private async Task BaglaOzelKod9() {
            string sql = SysmondStokOzelKodModel.GetSelectOzelKod9Sql();
            var rs = await ApiDb.GetDbDataListZip<SysmondStokOzelKodModel>(sql);
            if (!rs.Success) {
                MesajHataToast(rs.Message);            
                return;
                }
            ozelKod9?.Clear();
            ozelKod9 = null;
            RamTemizle(this);
            ozelKod9 = rs.Data.ToList();
            await Task.Delay(100);
            }

        private async Task BaglaOzelKod10() {
            string sql = SysmondStokOzelKodModel.GetSelectOzelKod10Sql();
            var rs = await ApiDb.GetDbDataListZip<SysmondStokOzelKodModel>(sql);
            if (!rs.Success) {
                MesajHataToast(rs.Message);          
                return;
                }
            ozelKod10?.Clear();
            ozelKod10 = null;
            RamTemizle(this);
            ozelKod10 = rs.Data.ToList();
            await Task.Delay(100);
            }
        private string SorguAyarla() {
            string sql = $"  ";
            return sql + SorguAyarlaGenel() + " " + SorguAyarlaTarih() + " ";
        }
        private string SorguAyarlaGenel() {
            string sql = "";
            if (Ara != null && !string.IsNullOrEmpty(Ara)) {
                sql = sql + $" and (ACTNAME Like('%{Ara}%') or DEPOTNAME Like('%{Ara}%') or ACTNO = '{Ara}'   or RECEIPTNO = '{Ara}'     )";
            }
            return sql;
        }
        private string SorguAyarlaTarih() {
            string sql = "";
            if (Tarih1 != null) {
                string? t = Tarih1?.ToString("yyyy-MM-dd");
                sql = sql + $" and Cast(TRANSDATE as Date) >='{t}'";
            }
            if (Tarih2 != null) {
                string? t = Tarih2?.ToString("yyyy-MM-dd");
                sql = sql + $" and Cast(TRANSDATE  as Date) <='{t}'";
            }
            return sql;
        }
        private void Grid_FocusedRowChanged(GridFocusedRowChangedEventArgs e) {
            if (e.DataItem != null) {
                aktifModel = (SysmondFaturaStokModel)e.DataItem;
            } else {
            }
        }
        private async void BtnAra_Click() {
            await BaglaData();
        }
        private async void TxtAra_KeyDown(KeyboardEventArgs e) {
            if (e.Key == "Enter" || e.Key == "F2" || e.Key == "NumpadEnter") {
                await BaglaData();
            }
        }
        private void Grid_RowClick(GridRowClickEventArgs e) {
            Row_Click();
        }
        private void Grid_CustomizeElement(GridCustomizeElementEventArgs e) {

        }
        private void Grid_RowDoubleClick(GridRowClickEventArgs e) {
            //Nav.NavigateTo("Alis-Fatura-Ekle?EvrakId=" + aktifModel.FisId, false);
            }
        /**/
        #region Sabit
        DateTime? sonClick = null;
        TimeSpan? msec; double? fark = 0;
        private void Row_Click() {
            if (sonClick != null) {
                msec = DateTime.Now - sonClick;
                fark = msec?.TotalMilliseconds;
                sonClick = DateTime.Now;
                if (fark > 100 && fark < 700) {
                    //BtnDuzenle_Click();
                }
            } else { sonClick = DateTime.Now; }
        }
        [Parameter]
        public string Sorgu { get; set; } = "";

        private bool disposedValue;
        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    hareketList.Clear();
                    hareketList = new();
                }
                disposedValue = true;
            }
        }
        #endregion
    }
}
