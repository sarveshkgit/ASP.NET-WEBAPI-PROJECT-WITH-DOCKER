using Dapper;
using System.Data;

namespace StudentManagementApp.Data
{
    public interface IDapperDbContext
    {
        IDbConnection GetDbConnection();
        //T Get<T>(string sp, DynamicParameters dynamicParameters, CommandType commandType = CommandType.StoredProcedure, int commandTimeout = 0);
        //List<T> GetAll<T>(string sp, DynamicParameters dynamicParameters, CommandType commandType = CommandType.StoredProcedure, int commandTimeout = 0);

        T ExecuteGet<T>(string sp, DynamicParameters dynamicParameters,  CommandType commandType = CommandType.StoredProcedure);
        List<T> ExecuteGetAll<T>(string sp, DynamicParameters dynamicParameters,CommandType commandType = CommandType.StoredProcedure);

        int Execute(string sp, DynamicParameters dynamicParameters,CommandType commandType = CommandType.StoredProcedure);

    }

}
