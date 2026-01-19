using CadastroLivros.API.Repositories;
using CadastroLivros.API.Services;
using Microsoft.OpenApi.Models;
using System.Text.Json;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURAR OS SERVIÇOS DO CONTAINER
builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Sistema de Cadastro de Livros API", Version = "v1" });
});

// 2. CONFIGURAR O CORS (Essencial para o Angular)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy.WithOrigins("http://localhost:4200") // URL do seu Angular
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

// 3. INJEÇÃO DE DEPENDÊNCIA (Exemplo do seu Service de Autor)
// Aqui você registra as classes que criaremos para o ADO.NET
builder.Services.AddScoped<IAutorRepository, AutorRepository>(); 
builder.Services.AddScoped<IAssuntoRepository, AssuntoRepository>(); 
builder.Services.AddScoped<ILivroRepository, LivroRepository>();
builder.Services.AddScoped<IFormaCompraRepository, FormaCompraRepository>();
builder.Services.AddScoped<IRelatorioService, RelatorioService>();

var app = builder.Build();

// 4. CONFIGURAR O PIPELINE DE REQUISIÇÕES (Middlewares)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// IMPORTANTE: UseCors deve vir antes de UseAuthorization e MapControllers
app.UseCors("AllowAngular");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();