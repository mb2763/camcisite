using By.Entities.Etiketler;
using By.Entities.Fatura;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace By.Business.Faturalar {
    public class FaturaHareketService : BaseServiceMS<FaturaHareket>, IFaturaHareketService {
        public FaturaHareketService(ConnectionStringModel model, ILogManager _ilogger) : base(model, _ilogger) {
            }
        }
    }
