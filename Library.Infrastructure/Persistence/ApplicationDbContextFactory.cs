using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DotNetEnv;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Library.Infrastructure.Persistence;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Cargar .env (desde la raíz de la solución)
        Env.Load();

        var server = Environment.GetEnvironmentVariable("MYSQL_SERVER");
        var port = Environment.GetEnvironmentVariable("MYSQL_PORT");
        var database = Environment.GetEnvironmentVariable("MYSQL_DATABASE");
        var user = Environment.GetEnvironmentVariable("MYSQL_USER");
        var password = Environment.GetEnvironmentVariable("MYSQL_PASSWORD");

        var cs = $"Server={server};Port={port};Database={database};User={user};Password={password};";

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseMySql(cs, ServerVersion.AutoDetect(cs));

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}

