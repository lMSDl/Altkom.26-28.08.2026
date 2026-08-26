using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

//string connectionString = "Server=(local);Database=EF;Integrated Security=True;Trust server certificate=true";

// Dodajemy źródła konfiguracji
IConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
configurationBuilder.AddJsonFile("appsettings.json");
IConfiguration configuration = configurationBuilder.Build();


//DI
var serviceCollection = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
// Rejestracja DbContext z użyciem DI
serviceCollection.AddDbContext<MyContext>(options => options.UseSqlServer(configuration.GetConnectionString("MyContextString"))
    .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information));
{
    var connectionString = configuration.GetConnectionString("MyContextString");
}
var serviceProvider = serviceCollection.BuildServiceProvider();


/*using (var context = new MyContext(connectionString))
{
    context.Database.EnsureCreated();
}*/

using (var context = ContextWithConnectionString(configuration))
{
    context.Database.EnsureDeleted();
}

using (var context = ContextWithDbContextOptions(configuration))
{
    context.Database.EnsureCreated();
}


static MyContext ContextWithConnectionString(IConfiguration configuration)
{
    //odczyt z appsettings.json
    var connectionString = configuration.GetConnectionString("MyContextString");

    return new MyContext(connectionString);
}

static MyContext ContextWithDbContextOptions(IConfiguration configuration)
{
    var connectionString = configuration.GetConnectionString("MyContextString");
    var options = new DbContextOptionsBuilder<MyContext>()
        .UseSqlServer(connectionString)
        .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
        .Options;

    return new MyContext(options);
}

static MyContext ContextWithDependencyInjection(ServiceProvider serviceProvider)
{
    return serviceProvider.GetRequiredService<MyContext>();
}