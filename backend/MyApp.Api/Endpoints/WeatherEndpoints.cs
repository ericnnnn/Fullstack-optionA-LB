public static class WeatherEndpoints
{
    public static IEndpointRouteBuilder MapWeatherEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/weather").WithTags("Weather");
        group.MapGet("", () => Results.Ok(new[] { new { city="LA", temp=27 } })).WithOpenApi();
        return app;
    }
}