using Bulleteo.Domain.Contracts;
using Bulleteo.Domain.Model.Entities;

namespace Bulleteo.Domain.Model.DTOs;

public class CityDTO() : AbstractDTO<City>()
{
    public string Name { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public override CityDTO WithEntity(City entity)
    {
        base.WithEntity(entity);
        Name = entity.Name;
        Latitude = entity.Coordinate.Latitude;
        Longitude = entity.Coordinate.Longitude;

        return this;
    }

    public override CityDTO WithDates(DateTime createdOn, DateTime lastUpdatedOn)
    {
        base.WithDates(createdOn, lastUpdatedOn);
        return this;
    }
}
