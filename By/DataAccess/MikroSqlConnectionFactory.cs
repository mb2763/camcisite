using System.Data;
using Microsoft.Data.SqlClient;
using By.Entities.Ayarlar;

namespace By.DataAccess {
    public interface IMikroSqlConnectionFactory {
        IDbConnection Create();
        }

    public class MikroSqlConnectionFactory : IMikroSqlConnectionFactory {
        private readonly MikroConnectionStringModel _connection;

        public MikroSqlConnectionFactory(MikroConnectionStringModel connection) {
            _connection = connection;
            }

        public IDbConnection Create() {
            return new SqlConnection(_connection.ConString);
            }
        }
    }