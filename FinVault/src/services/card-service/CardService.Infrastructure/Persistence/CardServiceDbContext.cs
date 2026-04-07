using CardService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CardService.Infrastructure.Persistence;

public class CardServiceDbContext(DbContextOptions<CardServiceDbContext> options) : DbContext(options)
{
    public DbSet<CreditCard> CreditCards => Set<CreditCard>();
    public DbSet<CardIssuer> CardIssuers => Set<CardIssuer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CardServiceDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}