using By.Business.ApiService.BaseServices;
using By.Business.ApiService.NewFolder.Services;

namespace By.Business.ApiService.NewFolder.BaseServices {
    public class ApiManager {
        public string FirmaId { get; set; }
         
        
        public ApiManager(string firmaId, MemDbContext memDb) {
            FirmaId = firmaId;
           
            MemDb = memDb;
        }

        public ApiDbService ApiDb { get { return new ApiDbService(new BaseApiService(FirmaId )); } }


        //  public ApiMikroCariService MikroCari { get { return new ApiMikroCariService(new BaseApiService(FirmaId,   MemDb)); } } 
        //  public ApiMikroStokService MikroStok { get { return new ApiMikroStokService(new BaseApiService(FirmaId,  MemDb)); } }
      
      //  public ApiMikroSiparisService MikroSiparis { get { return new ApiMikroSiparisService(new BaseApiService(FirmaId,   MemDb)); } }
        public ApiMikroUretimService MikroUretim { get { return new ApiMikroUretimService(new BaseApiService(FirmaId,   MemDb)); } }
     

         
        //Services.AddScoped<ApiMikroCariService>();
        //Services.AddScoped<ApiMikroStokService>();
       
    }
}
