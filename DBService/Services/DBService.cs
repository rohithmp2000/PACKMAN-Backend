using AuthAPI.Data;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Dynamic;

namespace PackmanOrderApi.DBService.Services
{
    public class DBService : IDBService
    {
        private readonly string _connectionString;
        public DBService(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("ROHITH_DB");
            _connectionString = connectionString;
        }
        //StoredProcedure Methods
        //---------------------------------
        //DataReaderAsync to call MSSQL StoredProcedure
        public async IAsyncEnumerable<IDataRecord> GetDataReaderAsync(string ProcedureName, List<SqlParameter> Parameters)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(ProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (Parameters != null && Parameters.Count > 0)
                    {
                        command.Parameters.AddRange(Parameters.ToArray());
                    }
                    await using (var reader = await command.ExecuteReaderAsync(CommandBehavior.CloseConnection))
                    {
                        while (await reader.ReadAsync())
                        {
                            yield return reader;
                        }
                    }
                }
            }
        }

        //DataReader to call MSSQL StoredProcedure
        public IEnumerable<IDataRecord> GetDataReader(string ProcedureName, List<SqlParameter> Parameters)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(ProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (Parameters != null && Parameters.Count > 0)
                    {
                        command.Parameters.AddRange(Parameters.ToArray());
                    }
                    using (var reader = command.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        while (reader.Read())
                        {
                            yield return reader;
                        }
                    }
                }
            }
        }

        //NonQueryAsync to call MSSQL StoredProcedure
        public async Task<int> ExecuteNonQueryAsync(string ProcedureName, List<SqlParameter> Parameters)
        {
            await using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                await using (var command = new SqlCommand(ProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (Parameters != null && Parameters.Count > 0)
                    {
                        command.Parameters.AddRange(Parameters.ToArray());
                    }
                    return await command.ExecuteNonQueryAsync();
                }
            }
        }

        //NonQuery to call MSSQL StoredProcedure
        public int ExecuteNonQuery(string ProcedureName, List<SqlParameter> Parameters)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(ProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (Parameters != null && Parameters.Count > 0)
                    {
                        command.Parameters.AddRange(Parameters.ToArray());
                    }
                    return command.ExecuteNonQuery();
                }
            }
        }

        //ScalarAsync to call MSSQL StoredProcedure to return single value
        public async Task<object> ExecuteScalarAsync(string procedureName, List<SqlParameter> parameters)
        {
            await using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = procedureName;

                if (parameters != null && parameters.Count > 0)
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                }
                connection.Open();
                return cmd.ExecuteScalar();
            }
        }

        //Scalar to call MSSQL StoredProcedure to return single value
        public object ExecuteScalar(string procedureName, List<SqlParameter> parameters)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = procedureName;

                if (parameters != null && parameters.Count > 0)
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                }
                connection.Open();
                return cmd.ExecuteScalar();
            }
        }
        //---------------------------------
        //Dynamic Function Methods
        //---------------------------------
        public List<dynamic> GetDynamicDataReaderDTFunction(string FunctionName, List<SqlParameter> Parameters)
        {
            var data = new List<dynamic>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open(SqlConnectionOverrides.OpenWithoutRetry);

                using (var command = new SqlCommand(FunctionName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if (Parameters != null && Parameters.Count > 0)
                    {
                        command.Parameters.AddRange(Parameters.ToArray());
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var result = new ExpandoObject() as IDictionary<string, object?>;

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                var columnName = reader.GetName(i);
                                var value = reader.IsDBNull(i) ? null : reader.GetValue(i);

                                if (value is string stringValue)
                                {
                                    value = stringValue.Replace("\n", " ").Replace("\r", " ").Trim();
                                }

                                result[columnName] = value;
                            }

                            data.Add(result);
                        }
                    }
                }
            }

            return data;
        }
    }
}