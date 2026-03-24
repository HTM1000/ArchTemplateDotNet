using ArchTemplateDotNet.Domain.Common;

namespace ArchTemplateDotNet.Domain.Products.Events;

public sealed record ProductPriceChangedEvent(Guid ProductId, Money OldPrice, Money NewPrice) : IDomainEvent;
