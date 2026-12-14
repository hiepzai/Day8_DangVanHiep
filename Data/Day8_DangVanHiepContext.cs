using Day8_DangVanHiep.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class Day8_DangVanHiepContext(DbContextOptions<Day8_DangVanHiepContext> options)
    : IdentityDbContext(options)
{
    public DbSet<Product> Product { get; set; } = default!;
}
