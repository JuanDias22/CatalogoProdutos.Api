using CatalogoProdutos.Api.Data;
using CatalogoProdutos.Api.Repositories;
using CatalogoProdutos.Api.Repositories.Interfaces;
using CatalogoProdutos.Api.Services;
using CatalogoProdutos.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using CatalogoProdutos.Api.Middleware;
using FluentValidation;
using CatalogoProdutos.Api.Models;
using CatalogoProdutos.Api.DTOs.Categorias;using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("CatalogoProdutosDb"));

builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();

builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();

builder.Services.AddScoped<IProdutoService, ProdutoService>();

builder.Services.AddScoped<ICategoriaService, CategoriaService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Catálogo de Produtos API",
        Version = "v1",
        Description = "API RESTful para gerenciamento de produtos e categorias."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath = Path.Combine(
        AppContext.BaseDirectory,
        xmlFile);

    options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    if (!context.Categorias.Any(c => c.Nome == "Sem Categoria"))
    {
        context.Categorias.Add(new Categoria
        {
            Nome = "Sem Categoria"
        });

        context.SaveChanges();
    }
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
