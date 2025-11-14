using CarsManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CarsManagement.Database;

public class CarsDbContext:DbContext
{
    public CarsDbContext(DbContextOptions<CarsDbContext> ops): base(ops)
    {
            
    }

    public DbSet<Cars> Cars { get; set; }
}
