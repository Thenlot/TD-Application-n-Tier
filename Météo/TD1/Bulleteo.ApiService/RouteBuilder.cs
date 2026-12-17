using Bulleteo.Domain.Repositories;
using Bulleteo.Domain.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Bulleteo.ApiService;

public static class RouteBuilder
{
    public static WebApplication MapBulleteoApi(this WebApplication app)
    {
        app.MapGroup("/api")
            .MapV1();

        return app;
    }

    private static RouteGroupBuilder MapV1(this RouteGroupBuilder group)
    {
        group.MapGroup("/v1")
            .MapForecast();

        return group;
    }

    private static RouteGroupBuilder MapForecast(this RouteGroupBuilder group)
    {
        var forecastGroup = group.MapGroup("/forecasts");

        forecastGroup.MapGet("/", (
            [FromQuery] DateOnly? date,
            [FromServices] IForecastRepository repo)
            => new SelectForecastsRequest(repo).Init(date).Run());

        forecastGroup.MapGet("/{id}", (int id, [FromServices] IForecastRepository repo)
            => new FetchForecastRequest(repo).Init(id).Run());

        forecastGroup.MapPost("/", (
            [FromBody] CreateForecastInput input,
            [FromServices] IForecastRepository repo)
            => new CreateForecastRequest(repo)
                .Init(input.Date, input.Min, input.Max, input.Code)
                .Run());

        return group;
    }
}

internal record CreateForecastInput(DateOnly Date, decimal Min, decimal Max, int Code);
