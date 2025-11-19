using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DUNA.DataAccessCore;
using DUNA.BusinessEntity;
using DUNA.CrosscuttingUtiles;
namespace DUNA.DataAccessImpl
{
    public class AuthUserDataAccessImpl
    {


        public async Task<bool> isUserValid(BusinessOAuth businessOAuth)
        {
            bool Result = false;
            if (!string.IsNullOrEmpty(businessOAuth.strUserName) && !string.IsNullOrEmpty(businessOAuth.strPassword))
            {

                string _connectionStringDes = await new Cifrado().Decrypt(Configuration.GetConnectionString());
                string[] strConect = _connectionStringDes.Split(';');
                string _connectionString = $"Data Source={strConect[0]};" +
                                            $"Initial Catalog={strConect[1]};" +
                                            $"Persist Security Info=True;" +
                                            $"User ID={strConect[2]};" +
                                            $"Password={strConect[3]};";


                Result = await new AuthUserDataAccessCore(_connectionString).ValidateUserAsync(businessOAuth);
                return Result;
            }
            else
            {
                return Result;
            }

        }


    }
}
