using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DUNA.BusinessEntity;

namespace DUNA.DataAccessCore
{
    public class AuthUserDataAccessCore
    {
        private readonly string _connectionString;


        public AuthUserDataAccessCore(string connectionString)
        {
            _connectionString = connectionString;
        }



        public async Task<bool> ValidateUserAsync(BusinessOAuth businessOAuth)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("Duna_OAuthApiUser", conn))
            {
                bool isValid = false;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", businessOAuth.strUserName);
                cmd.Parameters.AddWithValue("@PasswordHash", businessOAuth.strPassword);
                await conn.OpenAsync();
                SqlDataReader result = await cmd.ExecuteReaderAsync();

                if (await result.ReadAsync())
                {
                    isValid = Convert.ToBoolean(result["isValid"]);
                }
                return isValid;
            }
        }
    }
}
