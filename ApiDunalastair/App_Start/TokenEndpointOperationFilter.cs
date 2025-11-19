using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Web.Http.Description;



namespace webApiTokenAuthentication.App_Start
{
    public class TokenEndpointDocumentFilter : IDocumentFilter
    {
        public void Apply(SwaggerDocument swaggerDoc, SchemaRegistry schemaRegistry, IApiExplorer apiExplorer)
        {
            swaggerDoc.paths.Add("/token", new PathItem
            {
                post = new Operation
                {
                    tags = new List<string> { "Auth" },
                    summary = "Obtiene token OAuth2 (username/password)",
                    consumes = new List<string> { "application/x-www-form-urlencoded" },
                    produces = new List<string> { "application/json" },
                    parameters = new List<Parameter>
                    {
                        new Parameter
                        {
                            name = "grant_type",
                            @in = "formData",
                            required = true,
                            type = "string",
                            description = "Tipo de grant (debe ser 'password')"
                        },
                        new Parameter
                        {
                            name = "username",
                            @in = "formData",
                            required = true,
                            type = "string",
                            description = "Nombre de usuario"
                        },
                        new Parameter
                        {
                            name = "password",
                            @in = "formData",
                            required = true,
                            type = "string",
                            description = "Contraseña"
                        }
                    },
                    responses = new Dictionary<string, Response>
                    {
                        { "200", new Response { description = "Token generado correctamente" } },
                        { "400", new Response { description = "Solicitud inválida" } }
                    }
                }
            });
        }
    }
}