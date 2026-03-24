# ArchTemplateDotNet

Template de arquitetura .NET 10 seguindo os princípios de **Clean Architecture**, **DDD (Domain-Driven Design)** e **CQRS com MediatR**.

---

## Estrutura do Projeto

```
ArchTemplateDotNet/
├── ArchTemplateDotNet.API/                  # Camada de apresentação (Web API)
│   ├── Common/
│   │   └── ExceptionHandlingMiddleware.cs   # Middleware global de tratamento de erros
│   ├── Controllers/
│   │   └── ProductsController.cs            # Endpoints REST de produtos
│   ├── Program.cs                           # Ponto de entrada e configuração do app
│   ├── appsettings.json
│   └── appsettings.Development.json
│
├── ArchTemplateDotNet.Application/          # Camada de aplicação (CQRS + casos de uso)
│   ├── Abstractions/
│   │   ├── ICommand.cs                      # Marcador para comandos MediatR
│   │   └── IQuery.cs                        # Marcador para queries MediatR
│   ├── Common/
│   │   ├── Behaviors/
│   │   │   ├── LoggingBehavior.cs           # Pipeline: log automático de requisições
│   │   │   └── ValidationBehavior.cs        # Pipeline: validação via FluentValidation
│   │   ├── Exceptions/
│   │   │   └── ValidationException.cs       # Exceção de validação tipada
│   │   └── Interfaces/
│   │       └── IApplicationDbContext.cs     # Abstração do contexto EF Core
│   ├── Products/
│   │   ├── Commands/
│   │   │   ├── CreateProduct/
│   │   │   │   ├── CreateProductCommand.cs
│   │   │   │   ├── CreateProductCommandHandler.cs
│   │   │   │   ├── CreateProductCommandValidator.cs
│   │   │   │   └── CreateProductResponse.cs
│   │   │   └── UpdateProductPrice/
│   │   │       ├── UpdateProductPriceCommand.cs
│   │   │       ├── UpdateProductPriceCommandHandler.cs
│   │   │       └── UpdateProductPriceCommandValidator.cs
│   │   └── Queries/
│   │       ├── GetAllProducts/
│   │       │   ├── GetAllProductsQuery.cs
│   │       │   └── GetAllProductsQueryHandler.cs
│   │       └── GetProductById/
│   │           ├── GetProductByIdQuery.cs
│   │           ├── GetProductByIdQueryHandler.cs
│   │           └── GetProductByIdResponse.cs
│   └── DependencyInjection.cs               # Registro de serviços da camada
│
├── ArchTemplateDotNet.Domain/               # Camada de domínio (núcleo da aplicação)
│   ├── Common/
│   │   ├── AggregateRoot.cs                 # Base para raízes de agregado (com domain events)
│   │   ├── DomainException.cs               # Exceção base de domínio
│   │   ├── Entity.cs                        # Base para entidades com Id
│   │   ├── IDomainEvent.cs                  # Marcador de eventos de domínio (INotification)
│   │   └── ValueObject.cs                   # Base para value objects (igualdade por valor)
│   ├── Interfaces/
│   │   ├── IRepository.cs                   # Contrato genérico de repositório
│   │   └── IUnitOfWork.cs                   # Contrato de unit of work
│   ├── Specifications/
│   │   ├── BaseSpecification.cs             # Implementação base do padrão Specification
│   │   └── ISpecification.cs                # Contrato da Specification
│   └── Products/
│       ├── Events/
│       │   ├── ProductCreatedEvent.cs        # Evento: produto criado
│       │   └── ProductPriceChangedEvent.cs   # Evento: preço alterado
│       ├── Exceptions/
│       │   └── ProductNotFoundException.cs   # Exceção de domínio para produto não encontrado
│       ├── Interfaces/
│       │   └── IProductRepository.cs         # Contrato específico do repositório de produto
│       ├── Specifications/
│       │   ├── ActiveProductsSpecification.cs
│       │   └── ProductByIdSpecification.cs
│       ├── Money.cs                          # Value object de dinheiro (valor + moeda)
│       └── Product.cs                        # Agregado raiz de Produto
│
├── ArchTemplateDotNet.Infrastructure/       # Camada de infraestrutura (EF Core + PostgreSQL)
│   ├── Persistence/
│   │   ├── Configurations/
│   │   │   └── ProductConfiguration.cs      # Mapeamento Fluent API do EF Core
│   │   ├── Repositories/
│   │   │   ├── ProductRepository.cs         # Implementação do IProductRepository
│   │   │   └── Repository.cs                # Implementação genérica de IRepository<T>
│   │   ├── AppDbContext.cs                  # DbContext com publicação de domain events
│   │   ├── SpecificationEvaluator.cs        # Traduz Specification para IQueryable
│   │   └── UnitOfWork.cs                    # Implementação de IUnitOfWork
│   └── DependencyInjection.cs               # Registro de serviços da camada
│
└── ArchTemplateDotNet.slnx                  # Arquivo de solução
```

---

## Arquitetura

### Dependências entre camadas

```
API → Application → Domain
API → Infrastructure → Application → Domain
```

A **Domain** não depende de nada externo. A **Application** depende apenas do Domain. A **Infrastructure** implementa as abstrações definidas em Application e Domain.

### Padrões aplicados

| Padrão | Onde |
|---|---|
| CQRS | `Application/Products/Commands` e `Queries` |
| MediatR Pipeline | `ValidationBehavior`, `LoggingBehavior` |
| Repository | `Domain/Interfaces/IRepository`, `Infrastructure/Persistence/Repositories` |
| Unit of Work | `Domain/Interfaces/IUnitOfWork`, `Infrastructure/Persistence/UnitOfWork` |
| Specification | `Domain/Specifications`, `Infrastructure/Persistence/SpecificationEvaluator` |
| Domain Events | `AggregateRoot` + `IDomainEvent`, publicados no `AppDbContext.SaveChangesAsync` |
| Value Object | `Money`, `ValueObject` |
| Aggregate Root | `Product` |

---

## Tecnologias

| Tecnologia | Versão | Uso |
|---|---|---|
| .NET | 10 | Runtime e SDK |
| ASP.NET Core | 10 | Web API |
| Entity Framework Core | 10.0.3 | ORM |
| PostgreSQL (Npgsql) | 9.x | Banco de dados |
| MediatR | 12.4.1 | CQRS / Mediator |
| FluentValidation | 11.x | Validação de comandos |
| Scalar | 2.x | UI de documentação OpenAPI |

---

## Configuração

### Connection String

Em `appsettings.json` (ou `appsettings.Development.json`):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=arch_template;Username=postgres;Password=sua_senha"
  }
}
```

### Migrations

```bash
# Adicionar migration
dotnet ef migrations add NomeDaMigration --project ArchTemplateDotNet.Infrastructure --startup-project ArchTemplateDotNet.API

# Aplicar ao banco
dotnet ef database update --project ArchTemplateDotNet.Infrastructure --startup-project ArchTemplateDotNet.API
```

---

## Executar

```bash
dotnet restore
dotnet build
dotnet run --project ArchTemplateDotNet.API
```

A documentação interativa estará disponível em `https://localhost:{porta}/scalar/v1`.

---

## Fluxo de uma requisição (exemplo: CreateProduct)

```
POST /api/products
        │
        ▼
ProductsController.Create()
        │  envia CreateProductCommand via IMediator
        ▼
ValidationBehavior           ← valida via CreateProductCommandValidator
        │
        ▼
LoggingBehavior              ← loga entrada/saída
        │
        ▼
CreateProductCommandHandler
        │  cria Product (domínio), dispara ProductCreatedEvent
        │  persiste via IProductRepository + IUnitOfWork
        ▼
AppDbContext.SaveChangesAsync()
        │  publica domain events via IMediator
        ▼
ProductCreatedEvent handlers (se existirem)
```
