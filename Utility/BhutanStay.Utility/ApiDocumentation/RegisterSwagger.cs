using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace BhutanStay.Utility.ApiDocumentation;

public static class RegisterSwagger
{
    public static void ConfigureSwaggerService(this IServiceCollection self, string apiName, string version, string serverUrl = null)
    {
        self.AddSwaggerGen(c =>
        {
            if (!string.IsNullOrEmpty(serverUrl))
            {
                c.AddServer(new OpenApiServer()
                {
                    Url = serverUrl
                });
            }

            c.OperationFilter<SwaggerLanguageHeader>();
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = apiName,
                Version = version,
                Description = "Full documentation to " + apiName + " version" + version + " public API",
            });

            c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            c.IgnoreObsoleteProperties();

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header,
                    },
                    new List<string>()
                }
            });
        });
    }

    public static void ConfigureSwagger(this IApplicationBuilder self, string apiName, string version)
    {
        // Enable middleware to serve generated Swagger as a JSON endpoint.
        self.UseSwagger();

        // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), specifying the Swagger JSON endpoint.
        self.UseSwaggerUI(c =>
        {
            c.DocExpansion(DocExpansion.None);
            c.DocumentTitle = apiName;
            c.SwaggerEndpoint("../swagger/v1/swagger.json", apiName + " " + version);
            c.RoutePrefix = "swagger";
        });
    }
}