using LmsApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables()
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection");

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<LmsDbContext>(options =>
    options.UseSqlServer(connectionString)
           .EnableSensitiveDataLogging());

builder.Logging.AddFilter(
    "Microsoft.EntityFrameworkCore.Database.Command",
    LogLevel.Information);

using var host = builder.Build();

await using var scope = host.Services.CreateAsyncScope();

var context = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
