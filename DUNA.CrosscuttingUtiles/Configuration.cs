using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace DUNA.CrosscuttingUtiles
{
    public class Configuration
    {
        public static string GetConnectionString()
        {
            string connection = ConfigurationManager.ConnectionStrings["VcbMainDB"].ConnectionString;
            return connection;
        }


        public static async Task<string> GetConnectionStringBySede(int sede)
        {
            string _ConnectionString = string.Empty;
            switch (sede)
            {
                case 1:
                    _ConnectionString = "_VcbLCDB";
                    break;
                case 2:
                    _ConnectionString = "_VcbPEDB";
                    break;
                case 3:
                    _ConnectionString = "_VcbVNDB";
                    break;
                default:
                    _ConnectionString = "_VcbLCDB";
                    break;
            }
            string connection =  ConfigurationManager.ConnectionStrings[_ConnectionString].ConnectionString;
            return await Task.FromResult(connection);
        }
        public static string GetConfiguration(string NombreConfiguracion)
        {
            string configuration = ConfigurationManager.AppSettings[NombreConfiguracion];
            return configuration;
        }


    }
}
