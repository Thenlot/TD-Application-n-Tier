using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bulleteo.Infrastructure.Model;

[Table("Cities")]
public class CitySource
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 10)")]
    public decimal Latitude { get; set; }

    [Column(TypeName = "decimal(18, 10)")]
    public decimal Longitude { get; set; }

    [Required]
    public DateTime CreationDate { get; set; }

    [Required]
    public DateTime ModificationDate { get; set; }

    [InverseProperty("City")]
    public virtual ICollection<ForecastSource> Forecasts { get; } = [];
}
