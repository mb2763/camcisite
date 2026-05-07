using By.Business.ApiService.NewFolder.BaseServices;
using By.Entities.Mikro.MikroUretimler;
using By.QueryBuilder.Result;
namespace By.Business.ApiService.NewFolder.Services {
    public class ApiMikroUretimService {
        public IBaseApiService? Srv { get; set; }
        public ApiMikroUretimService(IBaseApiService? apiBase) {
            Srv = apiBase;
        }
        public async Task<IDataResult<List<MikroStokReceteAdetModel>>> GetMikroStokReceteList(string andwhere) {
            string url = "MikroUretim/MikroStokReceteList";
            Dictionary<string, object> prm = new Dictionary<string, object>();
            prm.Add("andwhere", andwhere.ToString());
            var rs = await Srv.ApiGetListTokenAsync<MikroStokReceteAdetModel>(url, prm);
            return rs;
        }
        public async Task<IDataResult<List<MikroStokReceteAdetModel>>> GetMikroStokReceteListZip(string andwhere) {
            try {
                string url = "MikroUretim/MikroStokReceteListZip";
                Dictionary<string, object> prm = new Dictionary<string, object>();
                prm.Add("andwhere", andwhere.ToString());
                var rs = await Srv.ApiGetZipTokenAsync<List<MikroStokReceteAdetModel>>(url, prm);
                return rs;
            } catch (Exception ex) {
                return new ErrorDataResult<List<MikroStokReceteAdetModel>>(ex.Message);
            }
        }
        public async Task<IDataResult<List<MikroStokReceteAdetModel>>> GetMikroUretimMalzemeListesi(string andwhere) {
            string url = "MikroUretim/MikroUretimMalzemeListesi";
            Dictionary<string, object> prm = new Dictionary<string, object>();
            prm.Add("andwhere", andwhere.ToString());
            var rs = await Srv.ApiGetListTokenAsync<MikroStokReceteAdetModel>(url, prm);
            return rs;
        }
        public async Task<IDataResult<List<MikroUretimMalzeme>>> GetMikroUretimMalzemeListesiZip(string andwhere) {
            try {
                string url = "MikroUretim/MikroUretimMalzemeListesiZip";
                Dictionary<string, object> prm = new Dictionary<string, object>();
                prm.Add("andwhere", andwhere.ToString());
                var rs = await Srv.ApiGetZipTokenAsync<List<MikroUretimMalzeme>>(url, prm);
                return rs;
            } catch (Exception ex) {
                return new ErrorDataResult<List<MikroUretimMalzeme>>(ex.Message);
            }
        }
        public async Task<IDataResult<List<MikroUretimMalzemeHareket>>> GetMikroUretimMalzemeDetayListesi(string andwhere) {
            string url = "MikroUretim/MikroUretimMalzemeDetayListesi";
            Dictionary<string, object> prm = new Dictionary<string, object>();
            prm.Add("andwhere", andwhere.ToString());
            var rs = await Srv.ApiGetListTokenAsync<MikroUretimMalzemeHareket>(url, prm);
            return rs;
        }
        public async Task<IDataResult<List<MikroUretimMalzemeHareket>>> GetMikroUretimMalzemeDetayListesiZip(string andwhere) {
            try {
                string url = "MikroUretim/MikroUretimMalzemeDetayListesiZip";
                Dictionary<string, object> prm = new Dictionary<string, object>();
                prm.Add("andwhere", andwhere.ToString());
                var rs = await Srv.ApiGetZipTokenAsync<List<MikroUretimMalzemeHareket>>(url, prm);
                return rs;
            } catch (Exception ex) {
                return new ErrorDataResult<List<MikroUretimMalzemeHareket>>(ex.Message);
            }
        }
        public async Task<IDataResult<MikroStokReceteMaliyetDoviz>> GetMikroStokReceteMaliyetDovizByStokKodu(string stokkodu) {
            string url = "MikroUretim/MikroStokReceteMaliyetDovizByStokKodu";
            Dictionary<string, object> prm = new Dictionary<string, object>();
            prm.Add("stokkodu", stokkodu.ToString());
            var rs = await Srv.ApiGetFirstTokenAsync<MikroStokReceteMaliyetDoviz>(url, prm);
            return rs;
        }
    }
}