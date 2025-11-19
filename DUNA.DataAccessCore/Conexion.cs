using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DUNA.CrosscuttingUtiles;

namespace DUNA.DataAccessCore
{
    public class Conexion
    {
        #region Variables
        private const string _proveedor = "System.Data.OracleClient";

        public string Proveedor => _proveedor;
        public string Ambiente { get; }

        private string _servidor;
        private string _baseDatos;
        private string _usuario;
        private string _password;
        private string _port;
        private string _sede;

        private DbConnection _dbConn;
        private string _cadenaConn;
        private string[] _cadenaConnDesc;

        public Conexion()
        {
            //_servidor = string.Empty;
            //_baseDatos = string.Empty;
            //_usuario = string.Empty;
            //_password = string.Empty;
            //_port = string.Empty;
            //_sede = string.Empty;

            //Ambiente = Config.GetDataConfigString("Ambiente");

            //_cadenaConn = Config.GetDataConfigString(Ambiente == "DSG" ? _keyConfigQA : _keyConfigPRD);
        }

        #endregion

        public DbConnection Conectar()
        {
            //var _cadenaConnDecode = Cifrar.Desencriptar(_cadenaConn);
            //_cadenaConnDesc = _cadenaConnDecode.Split(';');

            _servidor = _cadenaConnDesc[0];
            _port = _cadenaConnDesc[1];
            _baseDatos = _cadenaConnDesc[2];
            _usuario = _cadenaConnDesc[3];
            _password = _cadenaConnDesc[4];

            string str = "SERVER=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=" + _servidor + ")(PORT=" + _port + "))(CONNECT_DATA=(SERVICE_NAME=" + _baseDatos + ")));uid=" + _usuario + ";pwd=" + _password + ";";

            //Local.DBFactoria = DbProviderFactories.GetFactory(_proveedor);
            //DbConnectionStringBuilder builder = Local.DBFactoria.CreateConnectionStringBuilder();
            //builder.ConnectionString = str;
            //_dbConn = Local.DBFactoria.CreateConnection();
            //_dbConn.ConnectionString = builder.ConnectionString;
            return _dbConn;
        }


        public async Task<string> ConectarBySede(int sede)
        {
            string _connectionStringDes = await new Cifrado().Decrypt(await Configuration.GetConnectionStringBySede(sede));
            string[] strConect = _connectionStringDes.Split(';');
            string _connectionString = $"Data Source={strConect[0]};" +
                                        $"Initial Catalog={strConect[1]};" +
                                        $"Persist Security Info=True;" +
                                        $"User ID={strConect[2]};" +
                                        $"Password={strConect[3]};";

            return _connectionString;
        }
    }
}
