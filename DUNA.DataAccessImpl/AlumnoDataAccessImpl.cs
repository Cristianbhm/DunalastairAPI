using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DUNA.DataAccessCore;
using DUNA.BusinessEntity;
using DUNA.CrosscuttingUtiles;
using System.Data;
using System.Configuration;
using System.Xml.Linq;

namespace DUNA.DataAccessImpl
{
    public class AlumnoDataAccessImpl
    {
        public async Task<BusinessAlumno> GetInfoAlumno(int id_Alumno, int sede)
        {
            BusinessAlumno businessAlumno = new BusinessAlumno();
            //quitar de aqui y agregar a conexion 

            //string conn = "172.16.101.119\\SQLSERVER2019;VCB_VN;sa_duna;$ancerber007";

            //string ciofrada = await new Cifrado().Encrypt(conn);
            //_strConecction[0] = await Encrypt(";Servidor=" + cadena[0] + ";");
            //_strConecction[1] = await Encrypt(";BasedeDatos=" + cadena[1] + ";");
            //_strConecction[2] = await Encrypt(";Usuario=" + cadena[2] + ";");
            //_strConecction[3] = await Encrypt(";Password=" + cadena[3] + ";");


            //string _connectionStringDes = await new Cifrado().Decrypt(Configuration.GetConnectionStringBySede(sede));
            //string[] strConect = _connectionStringDes.Split(';');
            //string _connectionString = $"Data Source={strConect[0]};" +
            //                            $"Initial Catalog={strConect[1]};" +
            //                            $"Persist Security Info=True;" +
            //                            $"User ID={strConect[2]};" +
            //                            $"Password={strConect[3]};";
 

            //string _connectionString = "Data Source=LAPTOP-8MQGM7KE\\SQL2019DEV;Initial Catalog=VCB_LC;Persist Security Info=True;User ID=sa;Password=123456";

            string _connectionString = await new Conexion().ConectarBySede(sede); ;

            DataSet dataSet = await new AlumnoDataAccessCore(_connectionString).GetInfoAlumno(id_Alumno);
            if (dataSet != null)
            {
                DataRow row = dataSet.Tables[0].Rows[0];
                businessAlumno.id_Persona = Convert.ToInt32(row["id_Persona"].ToString());
                businessAlumno.id_Alumno = Convert.ToInt32(row["id_Alumno"].ToString());
                businessAlumno.id_Curso_Actual = Convert.ToInt32(row["id_Curso_Actual"].ToString());
                businessAlumno.nombreAlumno = row["nombreAlumno"].ToString();
                businessAlumno.Nivel = row["Nivel"].ToString();
                businessAlumno.id_Anno = Convert.ToInt32(row["id_Anno"].ToString());
                businessAlumno.ProfesorJefe = row["ProfesorJefe"].ToString();
                businessAlumno.nombreCurso = row["nombreCurso"].ToString();
                businessAlumno.Nombre = row["Nombre"].ToString();
                businessAlumno.Ap_Pat = row["Ap_Pat"].ToString();
                businessAlumno.Ap_Mat = row["Ap_Mat"].ToString();
                businessAlumno.UserName = row["UserName"].ToString();
            }

            return businessAlumno;
        }


        public async Task<List<BussinessAlumnoApoderados>> GetApoderadosAlumno(int id_Alumno, int sede)
        {
 
            List<BussinessAlumnoApoderados> listaApoderados = new List<BussinessAlumnoApoderados>();


            string _connectionString = await new Conexion().ConectarBySede(sede); ;

            DataSet dataSet = await new AlumnoDataAccessCore(_connectionString).GetApoderadosAlumno(id_Alumno);
            if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
            {

                foreach (DataRow row in dataSet.Tables[0].Rows)
                {

                    BussinessAlumnoApoderados apoderado = new BussinessAlumnoApoderados
                    {

                        id_tipo_relacion = Convert.ToInt32(row["id_Tipo_Relacion"].ToString()),
                        Parentezco = row["Parentezco"].ToString(),
                        Nombre = row["Nombre"].ToString(),
                        Apellido_Paterno = row["Apellido_Paterno"].ToString(),
                        Apellido_Materno = row["Apellido_Materno"].ToString(),
                        NombreCompleto = row["NombreCompleto"].ToString(),
                        Celular = row["Celular"].ToString(),
                        Email = row["Email"].ToString(),
                        Email2 = row["Email2"].ToString(),
                        Direccion = row["Direccion"].ToString(),
                        id_Comuna = Convert.ToInt32(row["id_Comuna"].ToString()),
                        Telefono = row["Telefono"].ToString(),
                        Fecha_Nacimiento = row["Fecha_Nacimiento"].ToString(),
                        UserName = row["UserName"].ToString(),
                        id_Apoderado = Convert.ToInt32(row["id_Apoderado"].ToString()),
                        Rut = row["Rut"].ToString(),
                        Estado = row["Estado"].ToString(),
                        esFinanciero = Convert.ToBoolean(row["esFinanciero"]) ? 1:0,
                        esAcademico = Convert.ToBoolean(row["esAcademico"]) ? 1 : 0,

                    };
                    listaApoderados.Add(apoderado);
                }
            }
            return listaApoderados;
        }
    }
}
