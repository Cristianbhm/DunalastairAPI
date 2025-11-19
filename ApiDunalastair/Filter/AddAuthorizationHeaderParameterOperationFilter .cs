using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Description;
using System.Web.Http.Controllers;
using System.Web.Http;

namespace webApiTokenAuthentication.Filters
{
    public class AddAuthorizationHeaderParameterOperationFilter : IOperationFilter
    {
        public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
        {
            // 1. Excluir explícitamente el endpoint /token (ajusta si tu ruta es diferente)
            var relativePath = apiDescription.RelativePath.TrimEnd('/');
            if (relativePath.Equals("token", System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // 2. Revisar si requiere autorización
            var actionAttrs = apiDescription.ActionDescriptor.GetCustomAttributes<AuthorizeAttribute>();
            var controllerAttrs = apiDescription.ActionDescriptor.ControllerDescriptor.GetCustomAttributes<AuthorizeAttribute>();

            var allowAnonymous = apiDescription.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any();

            bool requiresAuth = (actionAttrs.Any() || controllerAttrs.Any()) && !allowAnonymous;

            if (requiresAuth)
            {
                if (operation.parameters == null)
                    operation.parameters = new List<Parameter>();

                operation.parameters.Add(new Parameter
                {
                    name = "Authorization",
                    @in = "header",
                    description = "Token JWT. Formato: Bearer {token}",
                    required = true,
                    type = "string"
                });
            }
        }
    }

}
