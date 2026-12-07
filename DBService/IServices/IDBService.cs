using Microsoft.Data.SqlClient;
using System.Data;

namespace AuthAPI.Data
{
    public interface IDBService
    {
        //StoredProcedure Methods
        //---------------------------------
        IAsyncEnumerable<IDataRecord> GetDataReaderAsync(string ProcedureName, List<SqlParameter> Parameters);
        IEnumerable<IDataRecord> GetDataReader(string ProcedureName, List<SqlParameter> Parameters);
        Task<int> ExecuteNonQueryAsync(string ProcedureName, List<SqlParameter> Parameters);
        int ExecuteNonQuery(string ProcedureName, List<SqlParameter> Parameters);
        Task<object> ExecuteScalarAsync(string procedureName, List<SqlParameter> parameters);
        object ExecuteScalar(string procedureName, List<SqlParameter> parameters);
        //---------------------------------
        //Dynamic Function Methods
        //---------------------------------
        List<dynamic> GetDynamicDataReaderDTFunction(string FunctionName, List<SqlParameter> Parameters);
    }
}
