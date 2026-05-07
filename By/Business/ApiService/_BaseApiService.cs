using By.QueryBuilder.Result;
using By.QueryBuilder.Zip;
using Newtonsoft.Json;
using RestSharp;
namespace By.Business.ApiService.Services {
    public class BaseApiService {
        public string FirmaUrl { get; set; } = "";
        public string BasicToken { get; set; } = "";
        public BaseApiService(string firmaUrl, string basicToken) {
            FirmaUrl = firmaUrl;
            BasicToken = basicToken;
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
                    } else if (response.StatusCode == System.Net.HttpStatusCode.NotImplemented) {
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
                    } else if (response.StatusCode == System.Net.HttpStatusCode.NotImplemented) {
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
        public async Task<IDataResult<string>> ApiSaveTokenAsync<T>(string url, T ent, Dictionary<string, object> param = null) {
            try {
                string action = FirmaUrl + url;
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action.ToString().Trim(), Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(ent);
                if (param != null) {
                    foreach (var itm in param) {
                        request.AddQueryParameter(itm.Key, itm.Value.ToString());
                        }
                    }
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
        public async Task<IDataResult<string>> ApiSaveListTokenAsync<T>(string url, List<T> ents, Dictionary<string, object> param = null) {
            try {
                string action = FirmaUrl + url;
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action.ToString().Trim(), Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(ents);
                if (param != null) {
                    foreach (var itm in param) {
                        request.AddQueryParameter(itm.Key, itm.Value.ToString());
                        }
                    }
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


        public IDataResult<string> ApiSaveToken<T>(string url, T ent, Dictionary<string, object> param = null) {
            try {
                string action = FirmaUrl + url;
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action.ToString().Trim(), Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(ent);
                if (param != null) {
                    foreach (var itm in param) {
                        request.AddQueryParameter(itm.Key, itm.Value.ToString());
                        }
                    }
                var response = client.ExecutePost(request) as RestResponse;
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
        public IDataResult<string> ApiSaveListToken<T>(string url, List<T> ents, Dictionary<string, object> param = null) {
            try {
                string action = FirmaUrl + url;
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action.ToString().Trim(), Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(ents);
                if (param != null) {
                    foreach (var itm in param) {
                        request.AddQueryParameter(itm.Key, itm.Value.ToString());
                        }
                    }
                var response = client.ExecutePost(request) as RestResponse;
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

        public async Task<IDataResult<T>> ApiDbPostFirstAsync<T>(string url, string sqlIstek) {
            string action = FirmaUrl + url;
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action, Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(new ApiDbModel(sqlIstek));
                var response = await client.ExecutePostAsync<T>(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Data == null) {
                    return new ErrorDataResult<T>(" Kayıt Yok.");
                    } else if (response.StatusCode == System.Net.HttpStatusCode.NotImplemented) {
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
        public async Task<IDataResult<List<T>>> ApiDbPostListAsync<T>(string url, string sqlIstek) {
            string action = FirmaUrl + url;
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action, Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(new ApiDbModel(sqlIstek));
                var response = await client.ExecutePostAsync<IEnumerable<T>>(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Data == null) {
                    return new ErrorDataResult<List<T>>(" Kayıt Yok.");
                    } else if (response.StatusCode == System.Net.HttpStatusCode.NotImplemented) {
                    return new ErrorDataResult<List<T>>(" Kayıt Yok.");
                    } else if (response.StatusCode == System.Net.HttpStatusCode.OK) {
                    return new SuccessDataResult<List<T>>(response.Data.ToList());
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
        public async Task<IDataResult<string>> ApiPostModelAsync<T>(string url, string sql, T? ent) {
            string action = FirmaUrl + url;
            try {
                var client = new RestClient(FirmaUrl);
                var request = new RestRequest(action, Method.Post) { RequestFormat = DataFormat.Json };
                request.AddHeader("Authorization", BasicToken);
                request.AddBody(new ApiPostModel(sql, ent));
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
        public class ApiDbModel {
            public string Istek { get; set; }
            public ApiDbModel(string istek) {
                Istek = istek;
                }
            }
        public class ApiPostModel {
            public string Sql { get; set; }
            public object? Data { get; set; }
            public ApiPostModel(string sql, object data) {
                Sql = sql;
                Data = data;
                }
            }
        }
    }