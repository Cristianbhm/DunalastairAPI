using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System.Web;
using Microsoft.AspNet.Identity;
using ApiDunalastair.Models;
using DUNA.BusinessImpl;
using System.Net.Http;
using System.Web.Http;
using System.Threading.Tasks;



namespace ApiDunalastair.Controllers
{
    [Authorize]
    [RoutePrefix("api/Apoderado")]
    public class ApoderadoController : ApiController
    {
        private ApplicationUserManager _userManager;
        // GET: Apoderado
        public ApoderadoController()
        {
         
        }

        public ApoderadoController(ApplicationUserManager userManager,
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

        // GET api/Apoderado/GetBuscaApoderado
        [HostAuthentication(DefaultAuthenticationTypes.ExternalBearer)]
        [Route("GetBuscaApoderado")]
        public string GetBuscaApoderado(string rut,string nombre, string ap_pat, string ap_mat,int id_Estado, int id_Tipo_Apoderado, int estado_Fallecido)
        {
            return "Prueba";
        }
    }
}