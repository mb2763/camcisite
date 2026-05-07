using By.Entities.Models;
using By.QueryBuilder.Result;
using By.QueryBuilder.Zip;
using Newtonsoft.Json;
using RestSharp;
namespace By.Business.ApiService.NewFolder.BaseServices {
    public class BaseApiService : IBaseApiService {
        public ApiBilgiModel? Api { get; set; }
        public MemDbContext MemDb { get; set; }
        public string FirmaUrl { get; set; } = "";
        public string FirmaId { get; set; } = "";
        public string BasicToken { get; set; } = "";
        public BaseApiService(string firmaId, MemDbContext memDb) {
            MemDb = memDb;
            FirmaId = firmaId;
            GetApiBilgi();
        }
        private async void GetApiBilgi() {
            try {
                var rs = await MemDb.GetApiBilgiAsync(FirmaId);
                if (rs != null) {
                    Api = rs;
                    FirmaUrl = Api.GetUrl();
                    BasicToken = Api.BasicToken;
                }
            } catch (Exception ex) {
                throw new Exception("ApiServis Baseden Bilgi Alınamadı." + "\n" + ex.Message);
            }
        }
        public async Task<IDataResult<string>> ApiBaglantiVarmiAsync() {
            string action = FirmaUrl + "ApiGiris/BaglantiVarmi";
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action);
                var response = await client.GetAsync<string>(request);
                return new SuccessDataResult<string>(response);
            } catch (Exception ex) {
                return new ErrorDataResult<string>(ex.Message);
            }
        }
        public async Task<IDataResult<T>> ApiGetFirstTokenAsync<T>(string url, Dictionary<string, object> param = null) {
            try {
                string action = FirmaUrl + url;
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action);
                request.AddHeader("Authorization", BasicToken);
                if (param != null) {
                    foreach (var itm in param) {
                        request.AddQueryParameter(itm.Key, itm.Value.ToString());
                    }
                }
                var response = await client.ExecuteGetAsync<T>(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Data == null) {
                    return new ErrorDataResult<T>(" Kayıt Yok.");
                } else if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<T>(response.Data);
                } else {
                    string htmesaj = "";
                    if (response.ErrorException != null) {
                        htmesaj = response.ErrorException.Message;
                    }
                    return new ErrorDataResult<T>((response.Content ?? response.ErrorMessage) + htmesaj);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<T>(ex.Message);
            }
        }
        public async Task<IDataResult<List<T>>> ApiGetListTokenAsync<T>(string url, Dictionary<string, object> param = null) {
            try {
                string action = FirmaUrl + url;
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action);
                request.AddHeader("Authorization", BasicToken);
                if (param != null) {
                    foreach (var itm in param) {
                        request.AddQueryParameter(itm.Key, itm.Value.ToString());
                    }
                }
                var response = await client.ExecuteGetAsync<List<T>>(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Data == null) {
                    return new ErrorDataResult<List<T>>(" Kayıt Yok.");
                } else if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<List<T>>(response.Data);
                } else if (response.StatusCode == System.Net.HttpStatusCode.NotFound) {
                    return new ErrorDataResult<List<T>>(url + " adresi Bulunamadı.");
                } else {
                    string htmesaj = "";
                    if (response.ErrorException != null) {
                        htmesaj = response.ErrorException.Message;
                    }
                    return new ErrorDataResult<List<T>>((response.Content ?? response.ErrorMessage) + htmesaj);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<List<T>>(ex.Message);
            }
        }
        public async Task<IDataResult<T>> ApiGetZipTokenAsync<T>(string url, Dictionary<string, object> param = null) {
            try {
                var response = await ApiGetFirstTokenAsync<string>(url, param);
                if (response.IsError) {
                    return new ErrorDataResult<T>(response.Message);
                }
                string zip = response.Data;
                string jsn = ZipManager.ZipAcString(zip);
                var alinalar = JsonConvert.DeserializeObject<T>(jsn.Trim());
                return new SuccessDataResult<T>(alinalar);
            } catch (Exception ex) {
                return new ErrorDataResult<T>(ex.Message);
            }
        }
        public async Task<IDataResult<string>> ApiSaveTokenAsync<T>(string url, T ent) {
            try {
                string action = FirmaUrl + url;
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action.ToString().Trim(), Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(ent);
                var response = await client.ExecutePostAsync(request) as RestResponse;
                if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<string>(response.Content);
                } else {
                    string htmesaj = "";
                    if (response.ErrorException != null) {
                        htmesaj = response.ErrorException.Message;
                    }
                    return new ErrorDataResult<string>(response.Content ?? response.ErrorMessage + htmesaj);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<string>(ex.Message);
            }
        }
        public async Task<IDataResult<string>> ApiSaveListTokenAsync<T>(string url, List<T> ents) {
            try {
                string action = FirmaUrl + url;
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action.ToString().Trim(), Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(ents);
                var response = await client.ExecutePostAsync(request) as RestResponse;
                if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<string>(response.Content);
                } else {
                    string htmesaj = "";
                    if (response.ErrorException != null) {
                        htmesaj = response.ErrorException.Message;
                    }
                    return new ErrorDataResult<string>(response.Content ?? response.ErrorMessage + htmesaj);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<string>(ex.Message);
            }
        }
        /**/
        public async Task<IDataResult<T>> ApiDbPostFirstAsync<T>(string url, string sqlIstek) {
            string action = FirmaUrl + url;
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action, Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(new ApiDbModel(sqlIstek));
                var response = await client.ExecutePostAsync<T>(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<T>(response.Data);
                } else {
                    return new ErrorDataResult<T>(response.StatusCode + " ; " + response.ErrorMessage);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<T>(ex.Message);
            }
        }
        public async Task<IDataResult<List<T>>> ApiDbPostListAsync<T>(string url, string sqlIstek) {
            string action = FirmaUrl + url;
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action, Method.Post);
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(new ApiDbModel(sqlIstek));
                var response = await client.ExecutePostAsync<List<T>>(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<List<T>>(response.Data);
                } else {
                    string htmesaj = "";
                    if (response.ErrorException != null) {
                        htmesaj = response.ErrorException.Message;
                    }
                    return new ErrorDataResult<List<T>>((response.Content ?? response.ErrorMessage) + htmesaj);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<List<T>>(ex.Message);
            }
        }
        public async Task<IDataResult<T>> ApiDbPostZipAsync<T>(string url, string sqlIstek) {
            try {
                var response = await ApiDbPostFirstAsync<string>(url, sqlIstek);
                if (response.IsError) {
                    return new ErrorDataResult<T>(response.Message);
                }
                string zip = response.Data;
                string jsn = ZipManager.ZipAcString(zip);
                var alinalar = JsonConvert.DeserializeObject<T>(jsn.Trim());
                return new SuccessDataResult<T>(alinalar);
            } catch (Exception ex) {
                return new ErrorDataResult<T>(ex.Message);
            }
        }
        class ApiDbModel {
            public string Istek { get; set; }
            public ApiDbModel(string istek) {
                Istek = istek;
            }
        }
        /*
          public async Task<IDataResult<T>> ApiGetFirstAsync<T>(string url, Dictionary<string, object> param = null) {
            string action = FirmaUrl + url;
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action);
                if (param != null) {
                    foreach (var itm in param) {
                        request.AddQueryParameter(itm.Key, itm.Value.ToString());
                    }
                }
                var response = await client.ExecuteGetAsync<T>(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<T>(response.Data);
                } else {
                    string htmesaj = "";
                    if (response.ErrorException != null) {
                        htmesaj = response.ErrorException.Message;
                    }
                    return new ErrorDataResult<T>((response.Content ?? response.ErrorMessage) + htmesaj);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<T>(ex.Message);
            }
        }
        public async Task<IDataResult<List<T>>> ApiGetListAsync<T>(string url, Dictionary<string, object> param = null) {
            string action = FirmaUrl + url;
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action, Method.Get);
                if (param != null) {
                    foreach (var itm in param) {
                        request.AddQueryParameter(itm.Key, itm.Value.ToString());
                    }
                }
                var response = await client.ExecuteGetAsync<List<T>>(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<List<T>>(response.Data);
                } else {
                    string htmesaj = "";
                    if (response.ErrorException != null) {
                        htmesaj = response.ErrorException.Message;
                    }
                    return new ErrorDataResult<List<T>>((response.Content ?? response.ErrorMessage) + htmesaj);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<List<T>>(ex.Message);
            }
        }
        public async Task<IDataResult<T>> ApiGetZipAsync<T>(string url, Dictionary<string, object> param = null) {
            try {
                var response = await ApiGetFirstAsync<string>(url, param);
                if (response.IsError) {
                    return new ErrorDataResult<T>(response.Message);
                }
                string zip = response.Data;
                string jsn = ZipManager.ZipAcString(zip);
                var alinalar = JsonConvert.DeserializeObject<T>(jsn.Trim());
                return new SuccessDataResult<T>(alinalar);
            } catch (Exception ex) {
                return new ErrorDataResult<T>(ex.Message);
            }
        }
        public async Task<IDataResult<string>> ApiSaveAsync<T>(string url, T ent) {
            string action = FirmaUrl + url;
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action, Method.Post) { RequestFormat = DataFormat.Json };
                request.AddBody(ent);
                var response = await client.ExecutePostAsync<string>(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<string>(response.Data);
                } else {
                    return new ErrorDataResult<string>(response.StatusCode + " ; " + response.ErrorMessage);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<string>(ex.Message);
            }
        }
        public async Task<IDataResult<string>> ApiSaveListAsync<T>(string url, List<T> ents) {
            string action = FirmaUrl + url;
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action.ToString().Trim(), Method.Post) { RequestFormat = DataFormat.Json };
                request.AddJsonBody(ents);
                var response = await client.ExecutePostAsync(request) as RestResponse;
                if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<string>(response.Content);
                } else {
                    return new ErrorDataResult<string>(response.StatusCode + " ; " + response.ErrorMessage + " ; " + response.Content);
                }
            } catch (Exception ex) {
                return new ErrorDataResult<string>(ex.Message);
            }
        }
         */
    }
}