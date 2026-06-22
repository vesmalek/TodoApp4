using Microsoft.EntityFrameworkCore;
using TodoApp4.Models;

namespace TodoApp4.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<TodoItem> TodoItems { get; set; }
}