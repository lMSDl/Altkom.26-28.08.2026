using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleApp;

public static class MyContextFactory
{
    public static MyContext ContextWithConnectionString(IConfiguration configuration)
    {
        // odczyt z appsettings.json
        var connectionString = configuration.GetConnectionString("MyContextString");
        return new MyContext(connectionString);
    }

    public static MyContext ContextWithDbContextOptions(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MyContextString");
        var options = new DbContextOptionsBuilder<MyContext>()
            .UseSqlServer(connectionString)
            .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
            .Options;

        return new MyContext(options);
    }

    public static MyContext ContextWithDependencyInjection(ServiceProvider serviceProvider)
    {
        return serviceProvider.GetRequiredService<MyContext>();
    }

}