using By.Entities.Etiketler;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;

namespace By.Business.Etiketler {
    public class EtiketService : BaseServiceMS<Etiket>, IEtiketService {
        public EtiketService(ConnectionStringModel model, ILogManager _ilogger) : base(model, _ilogger) {
            }
        }
    }
