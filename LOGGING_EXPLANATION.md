# Logging changes in onlineshop

## Where logging was added

- `Web/Controllers/ProductController.cs` and `Web/Controllers/CotegoryController.cs`
  - Added `ILogger<ProductController>` and `ILogger<CategoriesController>`.
  - Added Information messages when controller actions start and finish.
  - This shows which API operation was called and which product/category was handled.
  - The product list logs the number of returned products.

- `Application/Services/ProductService.cs` and `Application/Services/CategoryService.cs`
  - Added `ILogger<ProductService>` and `ILogger<CategoryService>`.
  - Added Information messages around service operations.
  - These logs describe application/business operations. The services are registered in `Web/Program.cs`.

- `Infrastructure/Repositories/ProductRepository.cs` and `Infrastructure/Repositories/CategoryRepository.cs`
  - Added `ILogger<ProductRepository>` and `ILogger<CategoryRepository>`.
  - Added Information messages around database operations.
  - Added Error messages in `catch` blocks. The exception object is passed to `LogError`, so the log contains exception details.
  - Added a Warning when a category with the requested ID is not found.
  - After logging an error, `throw;` sends the same exception onward; the error is recorded, not hidden.

## How ILogger works

ASP.NET Core provides `ILogger<T>` through Dependency Injection. The constructor receives the logger and stores it in a private field. For example:

```csharp
public ProductController(
    IProductRepository productRepository,
    ILogger<ProductController> logger)
{
    // The framework supplies logger when it creates the controller.
}
```

The project uses methods that correspond to the log levels from the lecture:

- `LogInformation` — ordinary events and successful operations.
- `LogWarning` — an unusual situation, such as a category not being found.
- `LogError` — an operation failed; the exception is included.

Structured values are written with named placeholders, for example `{ProductId}` and `{ProductName}`. This keeps values separate and searchable in logging providers.

## Configuration and project name

- `Infrastructure/Data/Datebase.cs`: database name changed to `onlineshop` and password changed to `P7U0O8I9`.
- The solution file is now `onlineshop.slnx`, and the project folder is `onlineshop`.
- `Web/appsettings.json` already configures the default log level as `Information` and ASP.NET Core messages as `Warning`; that configuration was retained.

## Important

The database must already exist in PostgreSQL with the name `onlineshop`, and the `postgres` user must have the password `P7U0O8I9`. If your actual PostgreSQL database has another name or user, update the connection string in `Infrastructure/Data/Datebase.cs`.

The .NET SDK was not available in the editing environment, so `dotnet build` could not be run here. Run `dotnet build onlineshop.slnx` locally to verify compilation.
