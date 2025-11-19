using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using DUNA.CrosscuttingLog;

namespace DUNA.DataAccessCore
{
    public class Procedimientos
    {
        #region Variable

        private readonly Conexion _conx = new Conexion();
        //private readonly DataLog _registarLog = new DataLog();
        private DbConnection _dbConn;
        private DbTransaction _dbTran;
        private DbDataAdapter _dbAdp;
        private DbCommand _dbCmd;
        private DataSet _dsResult;
        private DataTable _dtResult;
        private string _variables = string.Empty;

        #endregion

        /// <summary>
        /// Genera apertura de Conexion
        /// </summary>
        /// <param name="opc">Verdadero si se genera transacción</param>
        public void AperturaDBConn(bool opc)
        {
            _dbConn = _conx.Conectar();
            _dbConn.Open();

            if (opc)
            {
                _dbTran = _dbConn.BeginTransaction();
            }
        }
        public void AperturaDBConnAsync(bool opc)
        {
            _dbConn = _conx.Conectar();
            _dbConn.OpenAsync();

            if (opc)
            {
                _dbTran = _dbConn.BeginTransaction();
            }
        }

        /// <summary>
        /// Genera cierre de Conexion con errores
        /// </summary>
        /// <param name="opc">Verdadero si se genera transacción</param>
        public void CierreDBConnError(bool opc)
        {
            if (_dbConn.State == ConnectionState.Open)
            {
                if (opc)
                {
                    _dbTran.Rollback();
                }
                _dbConn.Close();
            }
        }

        /// <summary>
        /// Genera cierre de Conexion
        /// </summary>
        /// <param name="opc">Verdadero si se genera transacción</param>
        public void CierreDBConn(bool opc)
        {
            if (_dbConn.State == ConnectionState.Open)
            {
                if (opc)
                {
                    _dbTran.Commit();
                }
                _dbConn.Close();
            }
        }

        /// <summary>
        /// Crea DBCommand
        /// </summary>
        /// <param name="nomProc">Nombre SP</param>
        private void NombreDBCmd(string nomProc)
        {
            _dbCmd = _dbConn.CreateCommand();
            _dbCmd.Connection = _dbConn;
            _dbCmd.CommandText = nomProc;
            _dbCmd.Parameters.Clear();
            _dbCmd.CommandType = CommandType.StoredProcedure;
            _dbCmd.CommandTimeout = 240;

            if (_dbTran != null)
            {
                _dbCmd.Transaction = _dbTran;
            }
        }

        /// <summary>
        /// Agrega Parametros a DBCommand
        /// </summary>
        /// <param name="param">Parametros SP</param>
        private void CamposDBCmd(DbParameter param)
        {
            _dbCmd.Parameters.Add(param);
        }

        /// <summary>
        /// Crea Parametros al SP
        /// </summary>
        /// <param name="name">Nombre Parametro BD</param>
        /// <param name="value">Valor de Campo</param>
        /// <param name="direccion">Direccion (entrada-salida)</param>
        /// <param name="type">Tipo de campo</param>
        /// <returns></returns>
        public DbParameter CreateParameter(string name, object value, ParameterDirection direccion = ParameterDirection.Input, DbType type = DbType.AnsiString)
        {
            _dbCmd = _dbConn.CreateCommand();
            DbParameter parameter2 = _dbCmd.CreateParameter();

            switch (_conx.Proveedor)
            {
                case "System.Data.SqlClient":
                    parameter2.ParameterName = name;
                    break;
                case "System.Data.OracleClient":
                    parameter2.ParameterName = name.Substring(1, name.Length - 1);
                    break;
            }

            parameter2.Value = RuntimeHelpers.GetObjectValue(value);

            if (direccion > 0)
            {
                parameter2.Direction = direccion;
            }

            return parameter2;
        }

        /// <summary>
        /// Ejecuta Sentencia SQL, retornando un DataTable
        /// </summary>
        /// <param name="sql">Query SQL</param>
        /// <returns></returns>
        public DataTable ConsultaQuery(string sql)
        {
            _dtResult = new DataTable();
            _dbCmd = _dbConn.CreateCommand();
            _dbCmd.CommandText = sql;
            _dbCmd.Connection = _dbConn;
            //_dbAdp = Local.DBFactoria.CreateDataAdapter();
            _dbAdp.SelectCommand = _dbCmd;
            _dbAdp.Fill(_dtResult);
            _dbAdp.Dispose();
            return _dtResult;
        }

        /// <summary>
        /// Ejecuta Sentencia SQL
        /// </summary>
        /// <param name="sql">Query SQL</param>
        public void ExecuteQuery(string sql)
        {
            _dtResult = new DataTable();
            _dbCmd = _dbConn.CreateCommand();
            _dbCmd.CommandText = sql;
            _dbCmd.Connection = _dbConn;
            _dbCmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Ejecuta Procedimiento (Select), regresando la primera columna de la primera fila.
        /// </summary>
        /// <param name="proc">Nombre Procedimiento</param>
        /// <param name="param">Parametros Procedimiento</param>
        /// <param name="paramOutput">Parametro de Salida</param>
        /// <param name="opc">Registra SP en BD</param>
        /// <returns></returns>
        public int ExecuteScalar(string proc, DbParameter[] param, [Optional, DefaultParameterValue("")] string paramOutput, [Optional, DefaultParameterValue(false)] bool opc)
        {
            _variables = string.Empty;
            NombreDBCmd(proc);
            if (param != null)
            {
                foreach (DbParameter parameter in param)
                {
                    CamposDBCmd(parameter);
                    switch (((int)((DbParameter)parameter).DbType))
                    {
                        case 5:
                        case 6:
                        case 16:
                            _variables = _variables + "'" + parameter.Value + "'| ";
                            break;
                        default:
                            _variables = _variables + parameter.Value + "| ";
                            break;
                    }
                }
                //if (_registarLog.ValidoProc(proc))
                //{
                //    RegistrarProcBD(proc, _variables);
                //}
            }
            if (_dbTran != null)
            {
                _dbCmd.Transaction = _dbTran;
            }

            if (paramOutput == null)
            {
                return Convert.ToInt32(_dbCmd.ExecuteScalar());
            }

            _dbCmd.ExecuteScalar();
            return Convert.ToInt32(RuntimeHelpers.GetObjectValue(_dbCmd.Parameters[paramOutput].Value));
        }

        /// <summary>
        /// Ejecuta Procedimiento (Select), regresando la primera columna de la primera fila.
        /// </summary>
        /// <param name="proc">Nombre Procedimiento</param>
        /// <param name="param">Parametros Procedimiento</param>
        /// <param name="paramOutput">Parametro de Salida</param>
        /// <param name="opc">Registra SP en BD</param>
        /// <returns></returns>
        public async Task<int> ExecuteScalarAsync(string proc, DbParameter[] param, [Optional, DefaultParameterValue("")] string paramOutput, [Optional, DefaultParameterValue(false)] bool opc)
        {
            _variables = string.Empty;
            NombreDBCmd(proc);
            if (param != null)
            {
                foreach (DbParameter parameter in param)
                {
                    CamposDBCmd(parameter);
                    switch (((int)((DbParameter)parameter).DbType))
                    {
                        case 5:
                        case 6:
                        case 16:
                            _variables = _variables + "'" + parameter.Value + "'| ";
                            break;
                        default:
                            _variables = _variables + parameter.Value + "| ";
                            break;
                    }
                }
                //if (_registarLog.ValidoProc(proc))
                //{
                //    RegistrarProcBD(proc, _variables);
                //}
            }
            if (_dbTran != null)
            {
                _dbCmd.Transaction = _dbTran;
            }

            await Task.Run(() =>
            {
                _dbCmd.ExecuteScalar();
            });

            return Convert.ToInt32(RuntimeHelpers.GetObjectValue(_dbCmd.Parameters[paramOutput].Value));
        }

        /// <summary>
        /// Ejecuta Procedimiento (Select), retornando un DbDataReader
        /// </summary>
        /// <param name="proc">Nombre Procedimiento</param>
        /// <param name="param">Parametros Procedimiento</param>
        /// <param name="opc">Registra SP en BD</param>
        /// <returns></returns>
        public DbDataReader ExecuteReader(string proc, DbParameter[] param, [Optional, DefaultParameterValue(false)] bool opc)
        {
            _variables = string.Empty;
            NombreDBCmd(proc);
            if (param != null)
            {
                foreach (DbParameter parameter in param)
                {
                    CamposDBCmd(parameter);
                    switch (((int)((DbParameter)parameter).DbType))
                    {
                        case 5:
                        case 6:
                        case 16:
                            _variables = _variables + "'" + parameter.Value + "'| ";
                            break;
                        default:
                            _variables = _variables + parameter.Value + "| ";
                            break;
                    }
                }
                //if (_registarLog.ValidoProc(proc))
                //{
                //    RegistrarProcBD(proc, _variables);
                //}
            }
            if (_dbTran != null)
            {
                _dbCmd.Transaction = _dbTran;
            }

            return _dbCmd.ExecuteReader();
        }

        /// <summary>
        /// Ejecuta Procedimiento (Select), retornando un DbDataReader
        /// </summary>
        /// <param name="proc">Nombre Procedimiento</param>
        /// <param name="param">Parametros Procedimiento</param>
        /// <param name="paramOutput">Parametro de Salida</param>
        /// <param name="opc">Registra SP en BD</param>
        /// <returns></returns>
        public int ExecuteNonQuery(string proc, DbParameter[] param, [Optional, DefaultParameterValue(false)] bool opc)
        {
            _variables = string.Empty;
            NombreDBCmd(proc);
            if (param != null)
            {
                foreach (DbParameter parameter in param)
                {
                    CamposDBCmd(parameter);
                    switch (((int)((DbParameter)parameter).DbType))
                    {
                        case 5:
                        case 6:
                        case 16:
                            _variables = _variables + "'" + parameter.Value + "'| ";
                            break;
                        default:
                            _variables = _variables + parameter.Value + "| ";
                            break;
                    }
                }
                //if (_registarLog.ValidoProc(proc))
                //{
                //    RegistrarProcBD(proc, _variables);
                //}
            }
            if (_dbTran != null)
            {
                _dbCmd.Transaction = _dbTran;
            }

            return _dbCmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Ejecuta Procedimiento (Select), retornando un DataSet
        /// </summary>
        /// <param name="proc">Nombre Procedimiento</param>
        /// <param name="param">Parametros Procedimiento</param>
        /// <param name="opc">Registra SP en BD</param>
        /// <returns>Retorna un DataSet</returns>
        public DataSet ExecuteDBCmdDs(string proc, DbParameter[] param, [Optional, DefaultParameterValue(false)] bool opc)
        {
            _variables = string.Empty;
            _dsResult = new DataSet();
            NombreDBCmd(proc);
            if (param != null)
            {
                foreach (DbParameter parameter in param)
                {
                    CamposDBCmd(parameter);
                    switch (((int)((DbParameter)parameter).DbType))
                    {
                        case 5:
                        case 6:
                        case 16:
                            _variables = _variables + "'" + parameter.Value + "'| ";
                            break;
                        default:
                            _variables = _variables + parameter.Value + "| ";
                            break;
                    }
                }
                //if (_registarLog.ValidoProc(proc))
                //{
                //    RegistrarProcBD(proc, _variables);
                //}
            }

            if (_conx.Proveedor == "System.Data.OracleClient")
            {
                DbParameter parameter2 = _dbCmd.CreateParameter();
                parameter2.ParameterName = "pResultado";
                parameter2.DbType = DbType.Object;
                parameter2.Direction = ParameterDirection.Output;

                //((OracleParameter)parameter2).OracleType = OracleType.Cursor;
                CamposDBCmd(parameter2);
            }
            if (_dbTran != null)
            {
                _dbCmd.Transaction = _dbTran;
            }

            //_dbAdp = Local.DBFactoria.CreateDataAdapter();
            _dbAdp.SelectCommand = _dbCmd;
            _dbAdp.Fill(_dsResult);
            _dbAdp.Dispose();
            return _dsResult;
        }

        /// <summary>
        /// Ejecuta Procedimiento (Select), retornando un DataTable
        /// </summary>
        /// <param name="proc">Nombre Procedimiento</param>
        /// <param name="param">Parametros Procedimiento</param>
        /// <param name="opc">Registra SP en BD</param>
        /// <returns>Retorna un DataTable</returns>
        public DataTable ExecuteDBCmdDt(string proc, DbParameter[] param, [Optional, DefaultParameterValue(false)] bool opc)
        {
            _variables = string.Empty;
            _dtResult = new DataTable();
            NombreDBCmd(proc);
            if (param != null)
            {
                foreach (DbParameter parameter in param)
                {
                    CamposDBCmd(parameter);
                    switch (((int)((DbParameter)parameter).DbType))
                    {
                        case 5:
                        case 6:
                        case 16:
                            _variables = _variables + "'" + parameter.Value + "'| ";
                            break;
                        default:
                            _variables = _variables + parameter.Value + "| ";
                            break;
                    }
                }

                //if (_registarLog.ValidoProc(proc))
                //{
                //    RegistrarProcBD(proc, _variables);
                //}
            }

            if (_conx.Proveedor == "System.Data.OracleClient")
            {
                DbParameter parameter2 = _dbCmd.CreateParameter();
                parameter2.ParameterName = "pResultado";
                parameter2.DbType = DbType.Object;
                parameter2.Direction = ParameterDirection.Output;

                //((OracleParameter)parameter2).OracleType = OracleType.Cursor;
                CamposDBCmd(parameter2);
            }
            if (_dbTran != null)
            {
                _dbCmd.Transaction = _dbTran;
            }

            //_dbAdp = Local.DBFactoria.CreateDataAdapter();
            _dbAdp.SelectCommand = _dbCmd;
            _dbAdp.Fill(_dtResult);
            _dbAdp.Dispose();
            return _dtResult;
        }
        /// <summary>
        /// Ejecuta Procedimiento (Select), retornando un DataTable
        /// </summary>
        /// <param name="proc">Nombre Procedimiento</param>
        /// <param name="param">Parametros Procedimiento</param>
        /// <param name="opc">Registra SP en BD</param>
        /// <returns>Retorna un DataTable</returns>
        public async Task<DataTable> ExecuteDBCmdDtAsync(string proc, DbParameter[] param, [Optional, DefaultParameterValue(false)] bool opc)
        {
            _variables = string.Empty;
            _dtResult = new DataTable();
            NombreDBCmd(proc);
            if (param != null)
            {
                foreach (DbParameter parameter in param)
                {
                    CamposDBCmd(parameter);
                    switch (((int)((DbParameter)parameter).DbType))
                    {
                        case 5:
                        case 6:
                        case 16:
                            _variables = _variables + "'" + parameter.Value + "'| ";
                            break;
                        default:
                            _variables = _variables + parameter.Value + "| ";
                            break;
                    }
                }
                //if (_registarLog.ValidoProc(proc))
                //{
                //    RegistrarProcBD(proc, _variables);
                //}
            }

            if (_conx.Proveedor == "System.Data.OracleClient")
            {
                //AperturaDBConnAsync(false);

                DbParameter parameter2 = _dbCmd.CreateParameter();
                parameter2.ParameterName = "pResultado";
                parameter2.DbType = DbType.Object;
                parameter2.Direction = ParameterDirection.Output;

                //((OracleParameter)parameter2).OracleType = OracleType.Cursor;
                CamposDBCmd(parameter2);
            }
            if (_dbTran != null)
            {
                _dbCmd.Transaction = _dbTran;
            }

            await Task.Run(() =>
            {
                //_dbAdp = Local.DBFactoria.CreateDataAdapter();
                _dbAdp.SelectCommand = _dbCmd;
                _dbAdp.Fill(_dtResult);
                _dbAdp.Dispose();

            });

            return _dtResult;
        }
        /// <summary>
        /// Ejecuta Procedimiento (Insert, Update, Delete)
        /// </summary>
        /// <param name="proc">Nombre Procedimiento</param>
        /// <param name="param">Parametros Procedimiento</param>
        /// <param name="opc">Registra SP en BD</param>
        public void ExecuteDML(string proc, DbParameter[] param, [Optional, DefaultParameterValue(false)] bool opc)
        {
            _variables = string.Empty;
            NombreDBCmd(proc);
            if (param != null)
            {
                foreach (DbParameter parameter in param)
                {
                    CamposDBCmd(parameter);
                    switch (((int)((DbParameter)parameter).DbType))
                    {
                        case 5:
                        case 6:
                        case 16:
                            _variables = _variables + "'" + parameter.Value + "'| ";
                            break;
                        default:
                            _variables = _variables + parameter.Value + "| ";
                            break;
                    }
                }
                //if (_registarLog.ValidoProc(proc))
                //{
                //    RegistrarProcBD(proc, _variables);
                //}
            }
            if (_dbTran != null)
            {
                _dbCmd.Transaction = _dbTran;
            }

            _dbCmd.ExecuteNonQuery();
            _dbCmd.Dispose();
        }
        private void RegistrarProcBD(string proc, string variables)
        {
            //DataLog.Registrar registrar = new DataLog.Registrar();
            //registrar.RegistrarConsulta(ErrorEntityLog.ModuloError, ErrorEntityLog.MetodoError, proc, variables);
        }

        public string GetAmbiente() => _conx.Ambiente;
    }
}
