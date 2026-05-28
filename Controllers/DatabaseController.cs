using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data.SqlClient;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    public class DatabaseController
    {
        private readonly string _connectionString = "Isolated_VPC_SQL_Server_String";

        public object ExecuteQuery(string queryTemplate, List<SqlParameter> boundParameters)
        {
            // Hata 72 savunmasında belirttiğimiz parametreli şablon mekanizması
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(queryTemplate, connection))
                {
                    foreach (var param in boundParameters)
                    {
                        command.Parameters.Add(param);
                    }
                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
        }

        public void BeginTransaction() { }
        public void CommitTransaction() { }
        public void RollbackTransaction() { }
    }
}
