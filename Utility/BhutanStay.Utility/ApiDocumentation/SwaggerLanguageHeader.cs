using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BhutanStay.Utility.ApiDocumentation;

public class SwaggerLanguageHeader(IServiceProvider serviceProvider) : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Parameters ??= new List<OpenApiParameter>();

        var enumList = (serviceProvider.GetService(typeof(IOptions<RequestLocalizationOptions>)) as IOptions<RequestLocalizationOptions>)?
            .Value.SupportedCultures?.Select(c => new OpenApiString(c.TwoLetterISOLanguageName)).ToList<IOpenApiAny>();

        operation.Parameters.Add(new OpenApiParameter()
        {
            Name = "Accept-Language",
            Schema = new OpenApiSchema
            {
                Type = "String",
                Enum = enumList,
            },
            In = ParameterLocation.Header,
            Description = "Supported languages",
            Required = false
        });
    }
}