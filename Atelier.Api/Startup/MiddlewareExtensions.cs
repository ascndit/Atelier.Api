using Scalar.AspNetCore;

namespace Atelier.Api.Startup;

public static class MiddlewareExtensions
{
    public static WebApplication UseApplicationPipeline(this WebApplication app)
    {
        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapGet("/", () => Results.Redirect("/swagger"))
                .ExcludeFromDescription();

            app.MapOpenApi();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "Atelier API v1");
                options.RoutePrefix = "swagger";
            });

            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();
        app.UseCors("FrontendPolicy");
        
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }
}