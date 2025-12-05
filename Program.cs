using Microsoft.EntityFrameworkCore;
using BookCatalogService.Data;
using BookCatalogService.Middlewares;
using BookCatalogService.Services;
using BookCatalogService.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Add controllers (so your API controllers actually work)
builder.Services.AddControllers();

// 2. Add Swagger services (so UseSwagger() / UseSwaggerUI() don't crash)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Register DbContext with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IBookRepository, BookRepository>();

builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

var app = builder.Build();

app.UseGlobalExceptionHandling();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Map controller routes (so your endpoints are reachable)
app.MapControllers();

app.Run();
