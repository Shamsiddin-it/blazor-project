using System;
using blazor.Entities;
using Microsoft.EntityFrameworkCore;

namespace blazor.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
