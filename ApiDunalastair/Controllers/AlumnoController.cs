 
using Microsoft.Owin.Security;
using System.Net.Http;
using System.Web.Http;
using Microsoft.AspNet.Identity.Owin;
using System.Collections.Generic;
using System.Web;
using Microsoft.AspNet.Identity;
using ApiDunalastair.Models; 
using DUNA.BusinessImpl;
using System.Linq;


using DUNA.BusinessEntity;
using System.Threading.Tasks;


namespace ApiDunalastair.Controllers
{
    [Authorize]
    [RoutePrefix("api/Alumno")]
    public class AlumnoController : ApiController
    {

        private ApplicationUserManager _userManager;
        // GET: Alumno
        public AlumnoController()
        {

        }

        public AlumnoController(ApplicationUserManager userManager,
        ISecureDataFormat<AuthenticationTicket> accessTokenFormat)
        {
            UserManager = userManager;
            AccessTokenFormat = accessTokenFormat;
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? Request.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        public ISecureDataFormat<AuthenticationTicket> AccessTokenFormat { get; private set; }


        // GET api/Account/GetAlumnoById
        [HostAuthentication(DefaultAuthenticationTypes.ExternalBearer)]
        [Route("GetAlumnoById")]
        public async Task<InfoAlumnoViewModel> GetAlumnoById(int id_Alumno, int sede)
        {
            BusinessAlumno businessAlumno = new BusinessAlumno();
            businessAlumno = await new BusinessAlumnoImpl().GetInfoAlumno(id_Alumno, sede);

            return new InfoAlumnoViewModel
            {
                id_Persona = businessAlumno.id_Persona,
                id_Alumno = businessAlumno.id_Alumno,
                id_Curso_Actual = businessAlumno.id_Curso_Actual,
                nombreAlumno = businessAlumno.nombreAlumno,
                Nivel = businessAlumno.Nivel,
                id_Anno = businessAlumno.id_Anno,
                ProfesorJefe = businessAlumno.ProfesorJefe,
                nombreCurso = businessAlumno.nombreCurso,
                Ap_Pat = businessAlumno.Ap_Pat,
                Ap_Mat = businessAlumno.Ap_Mat,
                UserName = businessAlumno.UserName
            };
        }

        [HostAuthentication(DefaultAuthenticationTypes.ExternalBearer)]
        [Route("GetApoderadoByIdAlumno")]
        public async Task<List<InfoApoderadoAlumnoViewModel>> GetApoderadoByIdAlumno(int id_Alumno, int sede)
        {
            List<BussinessAlumnoApoderados>  listApoderadosByAlumno = await new BusinessAlumnoImpl().GetApoderadosAlumno(id_Alumno, sede);

            List<InfoApoderadoAlumnoViewModel> listaViewModel = listApoderadosByAlumno.Select(b => new InfoApoderadoAlumnoViewModel
            {
                id_tipo_relacion = b.id_tipo_relacion,
                Parentezco = b.Parentezco,
                Nombre = b.Nombre,
                Apellido_Paterno = b.Apellido_Paterno,
                Apellido_Materno = b.Apellido_Materno,
                NombreCompleto = b.NombreCompleto,
                Celular = b.Celular,
                Email = b.Email,
                Email2 = b.Email2,
                id_Comuna = b.id_Comuna,
                Telefono = b.Telefono,
                Fecha_Nacimiento = b.Fecha_Nacimiento,
                UserName = b.UserName,
                id_Apoderado = b.id_Apoderado,
                Rut = b.Rut,
                Estado = b.Estado,
                esFinanciero = b.esFinanciero,
                esAcademico = b.esAcademico,


            }).ToList();

            return listaViewModel;
        }
    }
}