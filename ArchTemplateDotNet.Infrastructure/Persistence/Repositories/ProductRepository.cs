using ArchTemplateDotNet.Domain.Products;
using ArchTemplateDotNet.Domain.Products.Interfaces;

namespace ArchTemplateDotNet.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository(AppDbContext context)
    : Repository<Product>(context), IProductRepository
{
}
