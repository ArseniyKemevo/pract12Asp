using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ApiPracticWork.Config;

public class AuthorizeCheckOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var methodAttrs = context.MethodInfo.GetCustomAttributes(true);
        var controllerAttrs = context.MethodInfo.DeclaringType?.GetCustomAttributes(true) ?? [];

        if (methodAttrs.OfType<IAllowAnonymous>().Any())
            return;

        var hasAuthorize = methodAttrs.OfType<IAuthorizeData>().Any()
                           || controllerAttrs.OfType<IAuthorizeData>().Any();

        if (!hasAuthorize)
            return;

        operation.Security ??= new List<OpenApiSecurityRequirement>();
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = new List<string>()
        });
    }
}