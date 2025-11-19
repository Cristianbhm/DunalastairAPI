using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DUNA.BusinessEntity;
using System.Data.SqlClient;

namespace DUNA.DataAccessCore
{
    public  class AlumnoDataAccessCore
    {
        private readonly string _connectionString;


        public AlumnoDataAccessCore(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<DataSet> GetInfoAlumno(int id_Alumno)
        {
            var dataSet = new DataSet();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("Select_Alumno_by_idAlumno", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Alumno", id_Alumno);

                await conn.OpenAsync();
    
                adapter.Fill(dataSet);
            }
            return dataSet;
        }

        public async Task<DataSet> GetApoderadosAlumno(int id_Alumno)
        {
            var dataSet = new DataSet();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("Select_Apoderados_by_idAlumnno", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Alumno", id_Alumno);

                await conn.OpenAsync();

                adapter.Fill(dataSet);
            }
            return dataSet;
        }
    }
}
