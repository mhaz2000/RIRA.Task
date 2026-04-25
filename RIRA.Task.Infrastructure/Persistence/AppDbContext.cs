using Microsoft.EntityFrameworkCore;
using RIRA.InterviewTask.Domain.Entities;

namespace RIRA.InterviewTask.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Person> People { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Person>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.NationalCode).IsUnique();
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
        });
    }
}