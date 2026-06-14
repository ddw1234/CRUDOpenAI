using CRUD.CommonLayer.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace CRUD.RepositoryLayer
{
    public class AISearchRL : IAISearchRL
    {
        public readonly IConfiguration _configuration;
        public readonly SqlConnection _sqlConnection;
        int ConnectionTimeOut = 180;

        public AISearchRL(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlConnection = new SqlConnection(_configuration["ConnectionStrings:SqlServerDBConnection"]);
        }

        public async Task<AISearchResponse> SearchByCustomQuery(string whereClause)
        {
            AISearchResponse response = new AISearchResponse();
            response.Results = new List<ReadInformation>();
            response.IsSuccess = true;
            response.Message = "Successful";

            try
            {
                string query = $"SELECT * FROM CrudOperationTable {(string.IsNullOrEmpty(whereClause) ? "" : $"WHERE {whereClause}")}";

                using (SqlCommand sqlCommand = new SqlCommand(query, _sqlConnection))
                {
                    sqlCommand.CommandType = CommandType.Text;
                    sqlCommand.CommandTimeout = ConnectionTimeOut;
                    await _sqlConnection.OpenAsync();

                    using (SqlDataReader _sqlDataReader = await sqlCommand.ExecuteReaderAsync())
                    {
                        if (_sqlDataReader.HasRows)
                        {
                            while (await _sqlDataReader.ReadAsync())
                            {
                                ReadInformation result = new ReadInformation();
                                result.UserID = _sqlDataReader["ID"] != DBNull.Value ? Convert.ToInt32(_sqlDataReader["ID"]) : 0;
                                result.UserName = _sqlDataReader["UserName"] != DBNull.Value ? _sqlDataReader["UserName"].ToString() : string.Empty;
                                result.Age = _sqlDataReader["Age"] != DBNull.Value ? Convert.ToInt32(_sqlDataReader["Age"]) : 0;
                                response.Results.Add(result);
                            }
                        }
                        else
                        {
                            response.Message = "No data found matching the query";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Exception Message : " + ex.Message;
            }
            finally
            {
                await _sqlConnection.CloseAsync();
                await _sqlConnection.DisposeAsync();
            }

            return response;
        }
    }
}
