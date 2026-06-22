using Microsoft.EntityFrameworkCore;

namespace TodoApp4.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
}