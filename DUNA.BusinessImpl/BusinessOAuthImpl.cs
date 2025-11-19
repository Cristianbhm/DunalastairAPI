using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DUNA.CrosscuttingUtiles;
using DUNA.BusinessEntity;
using DUNA.DataAccessImpl;

namespace DUNA.BusinessImpl
{
    public class BusinessOAuthImpl
    {
        public async Task<bool> isUserValid(string username, string password)
        {
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {

                string strPassDesencript = await new Cifrado().Encrypt(password);
                BusinessOAuth businessOAuth = new BusinessOAuth();
                businessOAuth.strUserName = username;
                businessOAuth.strPassword = strPassDesencript;

                var Result = await new AuthUserDataAccessImpl().isUserValid(businessOAuth);

                return Result;
            }
            else
            {
                return false;
            }


        }

    }
}
