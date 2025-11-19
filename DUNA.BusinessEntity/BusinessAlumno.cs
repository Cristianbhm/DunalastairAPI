using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DUNA.BusinessEntity
{
    public class BusinessAlumno
    {
        public int id_Persona { get; set; }
        public int id_Alumno { get; set; }
        public int id_Curso_Actual { get; set; }
        public string nombreAlumno { get; set; }
        public string Nivel { get; set; }
        public int id_Anno { get; set; }
        public string ProfesorJefe { get; set; }
        public string nombreCurso { get; set; }
        public string Nombre { get; set; }
        public string Ap_Pat { get; set; }
        public string Ap_Mat { get; set; }
        public string UserName { get; set; }

        //Apoderados 
    }

    public class BussinessAlumnoApoderados
    {
        public int id_tipo_relacion { get; set; }
        public string Parentezco { get; set; }
        public string Nombre { get; set; }
        public string Apellido_Paterno { get; set; }
        public string Apellido_Materno { get; set; }
        public string NombreCompleto { get; set; }
        public string Celular { get; set; }
        public string Email { get; set; }
        public string Email2 { get; set; }
        public string Direccion { get; set; }   
        public int id_Comuna { get; set; }
        public string Telefono { get; set; }
        public string Fecha_Nacimiento { get;set; }
        public string UserName { get; set; }
        public int id_Apoderado { get; set; }
        public string Rut {  get; set; }
        public string Estado { get; set; }
        public int esFinanciero { get; set; }
        public int esAcademico { get; set; }
    }

}
