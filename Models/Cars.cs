using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarsManagement.Models;

[Table("Cars")]
public class Cars
{
    [Key]
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Model { get; set; }

    public required string Manufacturer { get; set; }

    public int? Year { get; set; }

    public int? Month { get; set; }

    public string? Color { get; set; }
}
