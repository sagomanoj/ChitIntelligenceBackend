using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Data;

public class ChitDbContext : DbContext
{
    public ChitDbContext(DbContextOptions<ChitDbContext> options) : base(options) { }

    public DbSet<Chit> Chits { get; set; }
    public DbSet<ChitTerm> ChitTerms { get; set; }
}