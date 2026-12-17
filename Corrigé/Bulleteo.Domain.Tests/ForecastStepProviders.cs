using Bulleteo.Domain.Model.DTOs;
using Bulleteo.Domain.Model.ValueObjects;
using Bulleteo.Domain.Repositories;
using Bulleteo.Domain.Requests;
using Microsoft.Extensions.Time.Testing;

namespace Bulleteo.Domain.Tests;

internal class ForecastStepProviders()
{
    private static readonly DateTime TODAY = new(2026, 6, 15);
    private static readonly FakeTimeProvider _timeProvider = new(TODAY);
    private static readonly ForecastRepositoryMock repository = new(_timeProvider);
    private const int CITY_ID = 1;

    private readonly CreateForecastRequest _request = new(repository);
    private ForecastDTO? _result;
    private ForecastDTO[]? _results;
    private Exception? _exception;

    private static void Init()
    {
        repository.Context.Clear();
        _timeProvider.AdjustTime(TODAY);
    }

    internal ForecastStepProviders GivenValidDataForAForecast(
        DateOnly date,
        decimal minTemperature,
        decimal maxTemperature,
        int wmoCode,
        int cityId)
    {
        Init();
        _request.Init(date, minTemperature, maxTemperature, wmoCode, cityId);
        return this;
    }

    internal ForecastStepProviders GivenExistingForecasts(int[] offsets)
    {
        Init();

        foreach (var offset in offsets)
        {
            _timeProvider.AdjustTime(TODAY.AddDays(offset));
            _ = _request.Init(
                new DateOnly(TODAY.Year, TODAY.Month, TODAY.Day).AddDays(offset),
                offset,
                offset + 25,
                offset % 4,
                CITY_ID).Run().Result;
        }

        return this;
    }

    internal ForecastStepProviders WhenWeCreateTheForecast()
    {
        _result = _request.Run().Result;
        return this;
    }

    internal ForecastStepProviders WhenWeFetchTheForecast(int id)
    {
        try
        {
            _result = new FetchForecastRequest(repository).Init(id).Run().Result;
        }
        catch (Exception e)
        {
            _exception = e;
        }
        return this;
    }

    internal ForecastStepProviders WhenWeSelectTheForecast(int offset)
    {
        var date = new DateOnly(TODAY.Year, TODAY.Month, TODAY.Day).AddDays(offset);
        _results = new SelectForecastsRequest(repository).Init(date, null).Run().Result;
        return this;
    }

    internal ForecastStepProviders ThenTheForecastIsCreated(
        DateOnly date,
        decimal min,
        decimal max,
        int codeValue)
    {
        Assert.NotNull(_result);
        Assert.Equal(date, _result.Date);
        Assert.Equal(min, _result.Min);
        Assert.Equal(max, _result.Max);

        var code = new WMOCode(codeValue);
        Assert.Equal(code.ImageKey, _result.ImageKey);
        Assert.Equal(code.Description, _result.Description);

        Assert.Equal(TODAY, _result.CreatedOn);
        Assert.Equal(TODAY, _result.LastUpdatedOn);
        return this;
    }

    internal ForecastStepProviders ThenTheForecastIsFetched(int id)
    {
        var data = repository.Context.FirstOrDefault(d => d.Id == id);
        Assert.NotNull(data);
        Assert.NotNull(_result);
        Assert.Equal(data, _result);
        return this;
    }

    internal ForecastStepProviders ThenTheForecastIsNotFetched(Type exceptionType)
    {
        Assert.Null(_result);
        Assert.NotNull(_exception);
        Assert.IsType(exceptionType, _exception);
        return this;
    }

    internal ForecastStepProviders ThenTheForecastsAreSelected(int expectedNumber, int offset)
    {
        Assert.NotNull(_results);
        Assert.Equal(expectedNumber, _results.Length);

        var date = new DateOnly(TODAY.Year, TODAY.Month, TODAY.Day).AddDays(offset);
        Assert.All(_results, forecast => Assert.Equal(date, forecast.Date));
        return this;
    }
}