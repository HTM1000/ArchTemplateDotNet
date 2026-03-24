using ArchTemplateDotNet.Domain.Common;

namespace ArchTemplateDotNet.Domain.Products.Events;

public sealed record ProductCreatedEvent(Guid ProductId, string Name) : IDomainEvent;
