using By.Entities.Etiketler;
using By.Entities.Fatura;
using By.Entities.FaturaEslestirme;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;

namespace By.Business.Faturalar {
    public class FaturaEslestirmeService : BaseServiceMS<FaturaEslestirme>, IFaturaEslestirmeService {
        public FaturaEslestirmeService(ConnectionStringModel model, ILogManager _ilogger) : base(model, _ilogger) {
            }
        }
    }
