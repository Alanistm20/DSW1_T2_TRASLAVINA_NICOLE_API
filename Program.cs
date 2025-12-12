using DotNetEnv;
using Library.Application.Interfaces;
using Library.Application.Mapping;
using Library.Application.Services;
using Library.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// 1) Cargar variables .env (antes de usar Configuration)
Env.Load();

// 2) Leer variables
var server = Environment.GetEnvironmentVariable("MYSQL_SERVER");
var port = Environment.GetEnvironmentVariable("MYSQL_PORT");
var database = Environment.GetEnvironmentVariable("MYSQL_DATABASE");
var user = Environment.GetEnvironmentVariable("MYSQL_USER");
var password = Environment.GetEnvironmentVariable("MYSQL_PASSWORD");

// 3) Construir connection string
var connectionString =
    $"Server={server};Port={port};Database={database};User={user};Password={password};";

// 4) Inyectar connection string para Infrastructure
builder.Configuration["ConnectionStrings:DefaultConnection"] = connectionString;

// 5) Controllers
builder.Services.AddControllers();

// 6) AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// 7) Infraestructura (DbContext, repos, UoW, etc.)
builder.Services.AddInfrastructure(builder.Configuration);

// 8) Application Services
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ILoanService, LoanService>();

// 9) CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod());
});

// 10) Swagger (Swashbuckle)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseHttpsRedirection();

app.UseCors("frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
