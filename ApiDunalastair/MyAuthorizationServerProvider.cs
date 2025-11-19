using Microsoft.Owin.Security.OAuth;
using System.Security.Claims;
using System.Threading.Tasks;
using DUNA.BusinessImpl;

namespace ApiDunalastair
{
    public class MyAuthorizationServerProvider : OAuthAuthorizationServerProvider
    {
#pragma warning disable CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica
        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
#pragma warning restore CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica
        {
            context.Validated();
        }


#pragma warning disable CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
#pragma warning restore CS1998 // El método asincrónico carece de operadores "await" y se ejecutará de forma sincrónica
        {

            //Tabla usuarios para token 
            //PROVEEDOR, USUARIO, CLAVE, ESTADO, FECHACREACION 
            //AQUI CONSULTAR VALIDACION DE USUARIO 
            //var isValidUser = await new  UsuarioDat
            //
            //aAccessImpl().isUserValid(context.Username, context.Password);

            bool isValidUser = await new BusinessOAuthImpl().isUserValid(context.UserName, context.Password);

            if (isValidUser)
            {

                var identity = new ClaimsIdentity(context.Options.AuthenticationType);
                identity.AddClaim(new Claim(ClaimTypes.Name, context.UserName));
                context.Validated(identity);
            }

            else
            {
                context.SetError("", "");
                return;
            }
        }
    }
}