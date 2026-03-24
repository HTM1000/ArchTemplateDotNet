using ArchTemplateDotNet.Application.Common.Interfaces;
using ArchTemplateDotNet.Domain.Common;
using ArchTemplateDotNet.Domain.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArchTemplateDotNet.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var aggregates = ChangeTracker
            .Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var result = await base.SaveChangesAsync(cancellationToken);

        foreach (var aggregate in aggregates)
        {
            foreach (var domainEvent in aggregate.DomainEvents)
                await mediator.Publish(domainEvent, cancellationToken);

            aggregate.ClearDomainEvents();
        }

        return result;
    }
}
