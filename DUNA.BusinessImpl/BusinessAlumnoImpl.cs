using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DUNA.BusinessEntity;
using DUNA.DataAccessImpl;

namespace DUNA.BusinessImpl
{
    public class BusinessAlumnoImpl
    {
        public async Task<BusinessAlumno> GetInfoAlumno(int id_Alumno, int sede)
        {
            AlumnoDataAccessImpl access = new AlumnoDataAccessImpl();
            BusinessAlumno result = await access.GetInfoAlumno(id_Alumno, sede);
            return result;  
        }


        public async Task<List<BussinessAlumnoApoderados>> GetApoderadosAlumno(int id_Alumno, int sede)
        {
            AlumnoDataAccessImpl access = new AlumnoDataAccessImpl();
            List<BussinessAlumnoApoderados> result = await access.GetApoderadosAlumno(id_Alumno, sede);
            return result;
        }
    }
}
