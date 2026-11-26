using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementApp.Data
{
    public class DapperDbContext : IDapperDbContext
    {
        private readonly IConfiguration _configuration;
        public DapperDbContext(IConfiguration configuration)
        {
                _configuration = configuration;
        }
        public int Execute(string sp, DynamicParameters dynamicParameters, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection con = GetDbConnection())
            {
                return con.Execute(sp, dynamicParameters, commandType: commandType);

            }
        }

        public T ExecuteGet<T>(string sp, DynamicParameters dynamicParameters, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection con = GetDbConnection())
            {
                return con.Query<T>(sp, dynamicParameters, commandType: commandType).FirstOrDefault();
            }

        }

        public List<T> ExecuteGetAll<T>(string sp, DynamicParameters dynamicParameters, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection con = GetDbConnection())
            {
                return con.Query<T>(sp, dynamicParameters, commandType: commandType).ToList();
            }

        }

        public IDbConnection GetDbConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("RdsConnectionApp"));
        }
    }
}
