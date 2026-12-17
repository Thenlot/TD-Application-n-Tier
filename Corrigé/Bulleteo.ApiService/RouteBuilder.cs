using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Repositories;
using Bulleteo.Domain.Requests;
using Bulleteo.Domain.Requests.Admin;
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
            .MapCity()
            .MapForecast()
            .MapAdmin();

        return group;
    }

    private static RouteGroupBuilder MapCity(this RouteGroupBuilder group)
    {
        var forecastGroup = group.MapGroup("/cities");

        forecastGroup.MapGet("/", (
            [FromQuery] string? nameTerm,
            [FromServices] ICityRepository repo)
            => new SelectCitiesRequest(repo).Init(nameTerm).Run());

        forecastGroup.MapGet("/{id}", (int id, [FromServices] ICityRepository repo)
            => new FetchCityRequest(repo).Init(id).Run());

        forecastGroup.MapPost("/", (
            [FromBody] CreateCityInput input,
            [FromServices] ICityRepository repo)
            => new CreateCityRequest(repo)
                .Init(input.Name, input.Latitude, input.Longitude)
                .Run());

        forecastGroup.MapPost("/bulk", async (
            [FromBody] CreateCityInput[] inputs,
            [FromServices] ICityRepository repo)
            =>
        {
            List<CityDTO> results = [];
            foreach (var input in inputs)
                results.Add(await new CreateCityRequest(repo)
                    .Init(input.Name, input.Latitude, input.Longitude)
                    .Run());
            return results;
        });

        return group;
    }

    private static RouteGroupBuilder MapForecast(this RouteGroupBuilder group)
    {
        var forecastGroup = group.MapGroup("/forecasts");

        forecastGroup.MapGet("/", (
            [FromQuery] DateOnly? date,
            [FromQuery] int? cityId,
            [FromServices] IForecastRepository repo)
            => new SelectForecastsRequest(repo).Init(date, cityId).Run());

        forecastGroup.MapGet("/{id}", (int id, [FromServices] IForecastRepository repo)
            => new FetchForecastRequest(repo).Init(id).Run());

        forecastGroup.MapPost("/", (
            [FromBody] CreateForecastInput input,
            [FromServices] IForecastRepository repo)
            => new CreateForecastRequest(repo)
                .Init(input.Date, input.Min, input.Max, input.Code, input.CityId)
                .Run());

        forecastGroup.MapPost("/bulk", async (
            [FromBody] CreateForecastInput[] inputs,
            [FromServices] IForecastRepository repo)
            =>
            {
                List<ForecastDTO> results = [];
                foreach (var input in inputs)
                    results.Add(await new CreateForecastRequest(repo)
                        .Init(input.Date, input.Min, input.Max, input.Code, input.CityId)
                        .Run());
                return results;
            });

        return group;
    }

    private static RouteGroupBuilder MapAdmin(this RouteGroupBuilder group)
    {
        var forecastGroup = group.MapGroup("/admin");

        forecastGroup.MapPost("/fetch", (
            [FromServices] IForecastRepository forecastRepository,
            [FromServices] ICityRepository cityRepository)
            => new FetchDataAdminCommand(forecastRepository, cityRepository).Run());

        return group;
    }
}

internal record CreateForecastInput(DateOnly Date, decimal Min, decimal Max, int Code, int CityId);
internal record CreateCityInput(string Name, decimal Latitude, decimal Longitude);
