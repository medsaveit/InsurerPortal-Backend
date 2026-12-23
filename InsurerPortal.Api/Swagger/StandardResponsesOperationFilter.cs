using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace InsurerPortal.Api.Swagger;

// Adds the error responses every endpoint can return, so each controller action does not need its own attributes.
// Success (200) comes from the action's return type (ActionResult<ApiResponse<T>>).
public sealed class StandardResponsesOperationFilter : IOperationFilter
{
    private static readonly (string Code, string Description)[] StandardResponses =
    [
        ("400", "Validation failed."),
        ("401", "Unauthorized. Wrong credentials or missing/expired token."),
        ("403", "Forbidden. The account is not allowed to use this endpoint."),
        ("500", "Unexpected server error."),
    ];

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Responses ??= new OpenApiResponses();

        foreach (var (code, description) in StandardResponses)
        {
            operation.Responses.TryAdd(code, new OpenApiResponse { Description = description });
        }
    }
}
