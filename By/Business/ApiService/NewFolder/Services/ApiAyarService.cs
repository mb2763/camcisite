using By.Business.ApiService.NewFolder.BaseServices;

namespace By.Business.ApiService.NewFolder.Services {
    public class ApiAyarService {
        IBaseApiService? Srv;

        public ApiAyarService(IBaseApiService? apiBase) {
            Srv = apiBase;
        }


    }
}
