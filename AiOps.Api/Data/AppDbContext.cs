using Microsoft.EntityFrameworkCore;
using AiOps.Api.Entities;

namespace AiOps.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
