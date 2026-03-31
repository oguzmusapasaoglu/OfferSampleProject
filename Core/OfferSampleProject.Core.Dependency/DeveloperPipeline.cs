using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

public static class DeveloperPipeline
{
    public static WebApplication UseDeveloperPipeline(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
            app.UseDeveloperExceptionPage();

        app.UseDeveloperExceptionPage();

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Sales Quotation API");
            c.RoutePrefix = "swagger";
            c.DisplayRequestDuration();
        });

        return app;
    }
}
