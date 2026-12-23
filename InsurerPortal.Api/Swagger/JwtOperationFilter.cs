using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace InsurerPortal.Api.Swagger;

public sealed class JwtOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var hasAuthorize = context.MethodInfo.DeclaringType?.GetCustomAttributes(typeof(AuthorizeAttribute), false).Length > 0
            || context.MethodInfo.GetCustomAttributes(typeof(AuthorizeAttribute), false).Length > 0;

        var hasAnonymous = context.MethodInfo.GetCustomAttributes(typeof(AllowAnonymousAttribute), false).Length > 0;

        if (!hasAuthorize || hasAnonymous)
            return;

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", null)] = []
        });
    }
}
