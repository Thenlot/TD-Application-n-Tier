using Bulleteo.Domain.Contracts;
using Bulleteo.Domain.Model.Entities;

namespace Bulleteo.Domain.Model.DTOs;

public class ForecastDTO() : AbstractDTO<Forecast>()
{
    public DateOnly Date { get; set; }
    public decimal Min { get; set; }
    public decimal Max { get; set; }
    public string ImageKey { get; set; } = "";
    public string Description { get; set; } = "";
    public string? UserNote { get; set; }
    public int? CityId { get; set; }

    public override ForecastDTO WithDates(DateTime createdOn, DateTime lastUpdatedOn)
    {
        base.WithDates(createdOn, lastUpdatedOn);
        return this;
    }

    public override ForecastDTO WithEntity(Forecast entity)
    {
        base.WithEntity(entity);
        Date = entity.Date;
        Min = entity.Min;
        Max = entity.Max;
        ImageKey = entity.Code.ImageKey;
        Description = entity.Code.Description;
        CityId = entity.CityId;
        UserNote = "";//Not implemented yet

        return this;
    }
}
