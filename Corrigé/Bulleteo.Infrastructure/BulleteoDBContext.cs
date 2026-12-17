using Bulleteo.Infrastructure.Model;
using Microsoft.EntityFrameworkCore;

namespace Bulleteo.Infrastructure;

public class BulleteoDBContext(DbContextOptions<BulleteoDBContext> options) : DbContext(options)
{
    public DbSet<CitySource> Cities { get; set; }
    public DbSet<ForecastSource> Forecasts { get; set; }
}
