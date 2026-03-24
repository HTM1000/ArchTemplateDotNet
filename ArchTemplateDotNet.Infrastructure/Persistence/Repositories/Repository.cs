using ArchTemplateDotNet.Domain.Common;
using ArchTemplateDotNet.Domain.Interfaces;
using ArchTemplateDotNet.Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace ArchTemplateDotNet.Infrastructure.Persistence.Repositories;

public class Repository<T>(AppDbContext context) : IRepository<T>
    where T : AggregateRoot
{
    protected readonly AppDbContext Context = context;
    private DbSet<T> DbSet => Context.Set<T>();

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet.FindAsync([id], cancellationToken);

    public async Task<T?> FirstOrDefaultAsync(ISpecification<T> spec, CancellationToken cancellationToken = default)
        => await SpecificationEvaluator.GetQuery(DbSet.AsQueryable(), spec)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec, CancellationToken cancellationToken = default)
        => await SpecificationEvaluator.GetQuery(DbSet.AsQueryable(), spec)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<T>> ListAllAsync(CancellationToken cancellationToken = default)
        => await DbSet.ToListAsync(cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await DbSet.AddAsync(entity, cancellationToken);

    public void Update(T entity) => DbSet.Update(entity);

    public void Remove(T entity) => DbSet.Remove(entity);
}
