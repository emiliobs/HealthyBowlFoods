using HealthyBowlFoods.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthyBowlFoods.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        try
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error configuring the database rules: {ex.Message}");
        }
    }
}