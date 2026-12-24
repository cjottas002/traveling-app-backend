using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;

namespace TravelingApp.Api.DependencyInjection
{
    public static class OpenApiServiceCollectionExtensions
    {
        public static IServiceCollection AddOpenApiDocument(this IServiceCollection services)
        {
            const string openApiVersion = "v1";
            services.AddOpenApi(openApiVersion, options =>
            {
                const string bearerScheme = JwtBearerDefaults.AuthenticationScheme;

                options.AddDocumentTransformer((document, _, _) =>
                {
                    document.Info.Title = "TravelingApp API";
                    document.Info.Version = openApiVersion;
                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                    document.Components.SecuritySchemes[bearerScheme] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT"
                    };
                    return Task.CompletedTask;
                });

                options.AddOperationTransformer((operation, context, _) =>
                {
                    var metadata = context.Description.ActionDescriptor.EndpointMetadata;
                    if (metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any())
                    {
                        operation.Security ??= [];
                        operation.Security.Add(new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference(bearerScheme, context.Document)] = []
                        });
                    }

                    return Task.CompletedTask;
                });
            });

            return services;
        }
    }
}
