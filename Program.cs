using System.Collections.Specialized;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};




List<Product> products = new List<Product>()
{
    new Product {Id = 1, Name = "Laptop" , Description="High Perfomance laptop", Price= 1200.00M},
    new Product { Id = 2, Name = "Mouse", Description = "Ergonomic wireless mouse", Price = 25.00M },
    new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 75.00M }
};


// GET with pagination + optional search
app.MapGet("/products",
    (int page, int pageSize, string? searchTerm, ILogger<Program> logger) =>
{
    logger.LogInformation("GET /products called with page={Page}, size={Size}, search='{Search}'",
                          page, pageSize, searchTerm);

    if (page < 1 || pageSize < 1)
    {
        logger.LogWarning("Invalid pagination parameters page={Page}, size={Size}", page, pageSize);
        return Results.BadRequest("Page and pageSize must be positive.");
    }

    var filtered = string.IsNullOrWhiteSpace(searchTerm)
        ? products
        : products.Where(p =>
            p.Name!.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            p.Description!.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

    var skip = (page - 1) * pageSize;
    var paged = filtered.Skip(skip).Take(pageSize);

    logger.LogInformation("Returning {Count} products", paged.Count());
    return Results.Ok(paged);
})
.WithName("GetProducts")
.WithOpenApi();


// GET product by ID
app.MapGet("/products/{id}",
    (int id, ILogger<Program> logger) =>
{
    logger.LogInformation("GET /products/{Id} requested", id);
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product == null)
    {
        logger.LogWarning("Product {Id} not found", id);
        return Results.NotFound();
    }

    return Results.Ok(product);
})
.WithName("GetProductsById")
.WithOpenApi();


// POST create product
app.MapPost("/products",
    (Product newProduct, ILogger<Program> logger) =>
{
    logger.LogInformation("POST /products creating new product: {@Product}", newProduct);

    if (newProduct == null ||
        string.IsNullOrWhiteSpace(newProduct.Name) ||
        string.IsNullOrWhiteSpace(newProduct.Description))
    {
        logger.LogWarning("Invalid product data submitted");
        return Results.BadRequest("Missing required product data");
    }

    newProduct.Id = products.Max(p => p.Id) + 1;
    products.Add(newProduct);

    logger.LogInformation("Product {Id} created", newProduct.Id);
    return Results.Created($"/products/{newProduct.Id}", newProduct);
})
.WithName("CreateProduct")
.WithOpenApi();


// PUT update product
app.MapPut("/product/{id}",
    (int id, Product updatedProduct, ILogger<Program> logger) =>
{
    logger.LogInformation("PUT /product/{Id} update requested", id);

    var product = products.FirstOrDefault(p => p.Id == id);
    if (product == null)
    {
        logger.LogWarning("Product {Id} not found for update", id);
        return Results.NotFound();
    }

    if (updatedProduct == null ||
        string.IsNullOrWhiteSpace(updatedProduct.Name) ||
        string.IsNullOrWhiteSpace(updatedProduct.Description))
    {
        logger.LogWarning("Invalid product data for update on {Id}", id);
        return Results.BadRequest("Missing required product data");
    }

    product.Name = updatedProduct.Name;
    product.Description = updatedProduct.Description;
    product.Price = updatedProduct.Price;

    logger.LogInformation("Product {Id} updated", id);
    return Results.NoContent();
})
.WithName("UpdateProduct")
.WithOpenApi();


// DELETE product
app.MapDelete("/products/{id}",
    (int id, ILogger<Program> logger) =>
{
    logger.LogInformation("DELETE /products/{Id} requested", id);

    var product = products.FirstOrDefault(p => p.Id == id);
    if (product == null)
    {
        logger.LogWarning("Product {Id} not found for deletion", id);
        return Results.NotFound();
    }

    products.Remove(product);
    logger.LogInformation("Product {Id} deleted", id);
    return Results.NoContent();
})
.WithName("DeleteProduct")
.WithOpenApi();





app.Run();


internal class Product
{
    public int Id{get; set;}
    public string? Name{get; set;}
    public string? Description{get; set;}
    public decimal Price{get; set;}
}



record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
