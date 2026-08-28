using DAL.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Models.Relations;
using Services.Interfaces;

namespace ConsoleApp;

public sealed class Repositories
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public Repositories(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    public async Task RunAsync()
    {
        using (var context = MyContextFactory.ContextWithDbContextOptions(_configuration))
        {
            IPeopleService peopleService = new PeopleRepository(context);

            var person = new Person { Name = "John", LastName = "Doe", PESEL = 12345678901 };
            person.Address = new Address { Street = "Main St", City = "Anytown", PostalCode = "12345" };
            int id = await peopleService.CreateAsync(person);

            context.ChangeTracker.Clear();

            person = await peopleService.GetByIdAsync(id, includeRelated: true);

            context.ChangeTracker.Clear();

            person.Id = 0;
            person.Address = new Address { Street = "x", City = "x", PostalCode = "x" };
            person.Name = "Tom";
            await peopleService.UpdateAsync(id, person);

            context.ChangeTracker.Clear();
            var omPeople = await peopleService.GetByStringAsync("om");
        }

        using (var scope = _serviceProvider.CreateScope())
        {
            var people = await scope.ServiceProvider.GetRequiredService<IPeopleService>().GetAllAsync();
            Console.WriteLine();
        }

        using (var scope = _serviceProvider.CreateScope())
        {
            var productsService = scope.ServiceProvider.GetRequiredService<ICrudService<Product, int>>();
            var products = await productsService.GetAllAsync();
        }

        using (var scope = _serviceProvider.CreateScope())
        {
            var carsService = scope.ServiceProvider.GetRequiredService<ICrudService<Car, int>>();
            var cars = await carsService.GetAllAsync();
        }
    }
}