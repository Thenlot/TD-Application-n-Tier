using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bulleteo.Infrastructure.Model;

[Table("Forecasts")]
public class ForecastSource
{
    [Key]
    public int Id { get; set; }

    [Required]
    public DateOnly Date { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MinTemperature { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MaxTemperature { get; set; }

    [Required]
    public int WmoCode { get; set; }

    [Required]
    public DateTime CreationDate { get; set; }

    [Required]
    public DateTime ModificationDate { get; set; }

    [Required]
    public int CityId { get; set; }

    [ForeignKey(nameof(CityId))]
    public virtual CitySource? City { get; set; }
}
