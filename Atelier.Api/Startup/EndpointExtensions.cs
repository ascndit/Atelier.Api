using Atelier.Api.Features.Catalog;

namespace Atelier.Api.Startup;

public static class EndpointExtensions
{
    public static WebApplication MapApplicationEndpoints(this WebApplication app)
    {
        app.MapCatalogEndpoints();

        return app;
    }
}