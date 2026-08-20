using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Jerion.Order.PublicApi.Options;

public class ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in provider.ApiVersionDescriptions)
            options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
    }

    private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
    {
        var openApiInfo = new OpenApiInfo
        {
            Title = "Gestor de Pedidos (Jerion.Order)",
            Description = "Construido com ASP.NET Core C# REST API, DDD, Princípios SOLID e Clean Architecture entre outros",
            Version = description.ApiVersion.ToString(),
            Contact = new OpenApiContact { Name = "Jerion Intelliwan", Email = "jerionc@gmail.com" }
        };

        if (description.IsDeprecated)
            openApiInfo.Description += " - API feita para exemplo com tudo que há de bom.";

        return openApiInfo;
    }
}