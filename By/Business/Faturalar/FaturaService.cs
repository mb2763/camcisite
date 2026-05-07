using By.Entities.Etiketler;
using By.Entities.Fatura;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;

namespace By.Business.Faturalar {
    public class FaturaService : BaseServiceMS<Fatura>, IFaturaService {
        public FaturaService(ConnectionStringModel model, ILogManager _ilogger) : base(model, _ilogger) {
            }
        }
    }
