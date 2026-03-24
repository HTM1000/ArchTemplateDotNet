using ArchTemplateDotNet.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace ArchTemplateDotNet.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
