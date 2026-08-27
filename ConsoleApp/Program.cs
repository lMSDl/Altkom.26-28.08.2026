using ConsoleApp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

ServiceProvider serviceProvider = AppComposition.BuildServiceProvider(configuration);
DatabaseMigrator.Migrate(() => MyContextFactory.ContextWithDependencyInjection(serviceProvider));







