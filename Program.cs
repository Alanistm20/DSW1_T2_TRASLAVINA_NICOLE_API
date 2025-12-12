using DotNetEnv;
using Library.Application.Interfaces;
using Library.Application.Mapping;
using Library.Application.Services;
using Library.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);


Env.Load();


var server = Environment.GetEnvironmentVariable("MYSQL_SERVER");
var port = Environment.GetEnvironmentVariable("MYSQL_PORT");
var database = Environment.GetEnvironmentVariable("MYSQL_DATABASE");
var user = Environment.GetEnvironmentVariable("MYSQL_USER");
var password = Environment.GetEnvironmentVariable("MYSQL_PASSWORD");


var connectionString =
    $"Server={server};Port={port};Database={database};User={user};Password={password};";


builder.Configuration["ConnectionStrings:DefaultConnection"] = connectionString;


builder.Services.AddControllers();


builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ILoanService, LoanService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod());
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseCors("frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
