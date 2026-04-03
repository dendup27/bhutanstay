using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BhutanStay.Utility.Helpers;

public class BodyParameterFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.ApiDescription.HttpMethod?.ToUpper();
        if (method is not ("POST" or "PUT" or "DELETE")) return;

        var bodyParams = context.MethodInfo.GetParameters().Where(p => p.ParameterType.IsClass && p.ParameterType != typeof(string)).ToList();

        if (!bodyParams.Any()) return;

        // Remove wrongly inferred query parameters
        foreach (var param in bodyParams)
        {
            var toRemove = operation.Parameters.Where(p => p.Name.Equals(param.Name, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var p in toRemove)
                operation.Parameters.Remove(p);
        }

        // Generate request body
        var bodyType = bodyParams.First().ParameterType;
        var schema = context.SchemaGenerator.GenerateSchema(bodyType, context.SchemaRepository);

        operation.RequestBody = new OpenApiRequestBody
        {
            Required = true,
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["application/json"] = new() { Schema = schema }
            }
        };
    }
}