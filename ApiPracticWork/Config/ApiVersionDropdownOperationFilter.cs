using System.Text.Json.Nodes;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ApiPracticWork.Config;

public class ApiVersionDropdownOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

        if (metadata.OfType<ApiVersionNeutralAttribute>().Any())
        {
            if (operation.Parameters is not null)
            {
                var neutralParam = operation.Parameters
                    .FirstOrDefault(p => string.Equals(p.Name, "api-version", StringComparison.OrdinalIgnoreCase));
                if (neutralParam is not null)
                {
                    operation.Parameters.Remove(neutralParam);
                }
            }

            return;
        }

        var controllerVersions = metadata
            .OfType<ApiVersionAttribute>()
            .SelectMany(a => a.Versions)
            .ToList();

        var mappedVersions = metadata
            .OfType<MapToApiVersionAttribute>()
            .SelectMany(a => a.Versions)
            .ToList();

        var currentApiVersion = context.ApiDescription.GroupName is { Length: > 1 } groupName &&
                                groupName.StartsWith('v') &&
                                ApiVersionParser.Default.TryParse(groupName.AsSpan(1), out var parsedVersion)
            ? parsedVersion
            : null;

        var availableVersions = controllerVersions.Count > 0
            ? controllerVersions
            : mappedVersions.Count > 0
                ? mappedVersions
                : currentApiVersion is not null
                    ? [currentApiVersion]
                    : [new ApiVersion(1, 0)];

        var formattedVersions = availableVersions
            .Select(FormatVersion)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(v => v, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var defaultVersion = currentApiVersion is not null
            ? FormatVersion(currentApiVersion)
            : formattedVersions[0];

        operation.Parameters ??= new List<IOpenApiParameter>();

        var existingParam = operation.Parameters
            .FirstOrDefault(p => string.Equals(p.Name, "api-version", StringComparison.OrdinalIgnoreCase));

        if (existingParam is not null)
        {
            operation.Parameters.Remove(existingParam);
        }

        var enumValues = formattedVersions
            .Select(v => (JsonNode)JsonValue.Create(v)!)
            .ToList();

        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "api-version",
            In = ParameterLocation.Query,
            Required = true,
            Description = "Версия REST API (выберите значение из списка)",
            Schema = new OpenApiSchema
            {
                Type = JsonSchemaType.String,
                Enum = enumValues,
                Default = JsonValue.Create(defaultVersion)
            }
        });
    }

    private static string FormatVersion(ApiVersion version)
    {
        return version.MinorVersion.HasValue
            ? $"{version.MajorVersion}.{version.MinorVersion.Value}"
            : $"{version.MajorVersion}.0";
    }
}
