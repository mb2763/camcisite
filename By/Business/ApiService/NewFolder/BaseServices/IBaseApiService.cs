using By.Entities.Models;
using By.QueryBuilder.Result;
namespace By.Business.ApiService.NewFolder.BaseServices {
    public interface IBaseApiService {
        public ApiBilgiModel? Api { get; set; }
        public MemDbContext MemDb { get; set; }
        public string FirmaUrl { get; set; }
        public string FirmaId { get; set; }
        public string BasicToken { get; set; }
     
        Task<IDataResult<string>> ApiBaglantiVarmiAsync();
        Task<IDataResult<T>> ApiGetFirstTokenAsync<T>(string url, Dictionary<string, object> param = null);
        Task<IDataResult<List<T>>> ApiGetListTokenAsync<T>(string url, Dictionary<string, object> param = null);
        Task<IDataResult<T>> ApiGetZipTokenAsync<T>(string url, Dictionary<string, object> param = null);
        Task<IDataResult<string>> ApiSaveTokenAsync<T>(string url, T ent);
        Task<IDataResult<string>> ApiSaveListTokenAsync<T>(string url, List<T> ents);
       

        Task<IDataResult<T>> ApiDbPostFirstAsync<T>(string url, string sqlIstek);
        Task<IDataResult<List<T>>> ApiDbPostListAsync<T>(string url, string sqlIstek);
        Task<IDataResult<T>> ApiDbPostZipAsync<T>(string url, string sqlIstek);


        /*
          Task<IDataResult<T>> ApiGetFirstAsync<T>(string url, Dictionary<string, object> param = null);
        Task<IDataResult<List<T>>> ApiGetListAsync<T>(string url, Dictionary<string, object> param = null);
        Task<IDataResult<T>> ApiGetZipAsync<T>(string url, Dictionary<string, object> param = null);
        Task<IDataResult<string>> ApiSaveAsync<T>(string url, T ent);
        Task<IDataResult<string>> ApiSaveListAsync<T>(string url, List<T> ents);
         
         */
    }
}