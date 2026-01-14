using RepositoryStore.Data;
using Microsoft.EntityFrameworkCore;
using RepositoryStore.Repositories;
using RepositoryStore.Repositories.Abstractions;
using RepositoryStore.Models;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(x=>x.UseSqlServer(connectionString));


builder.Services.AddTransient<IProductRepository, ProductRepository>();

var app = builder.Build();
app.MapGet("/", () => "Hello World!");

app.MapGet("/v1/products", async (CancellationToken token, IProductRepository repository, int skip = 0, int take = 25)
    => Results.Ok(await repository.GetAllAsync(skip, take, token)));

app.MapGet("/v1/products/{id}", async (CancellationToken token, IProductRepository repository, int id)
    => Results.Ok(await repository.GetByIdAsync(id)));

app.MapPost("/v1/products", async (CancellationToken token, IProductRepository repository, Product product)
    => Results.Ok(await repository.CreateAsync(product, token)));

app.MapPut("/v1/products/{id}", async (CancellationToken token, IProductRepository repository, int id, Product product)
    => Results.Ok(await repository.UpdateAsync( product, token)));

app.MapDelete("/v1/products/{id}", async (CancellationToken token, IProductRepository repository, int id) =>

{
    var product = await repository.GetByIdAsync(id);
    if (product is null)
    return Results.NotFound();
    
    await repository.DeleteAsync (product, token);
    return Results.NoContent();
});
app.Run();