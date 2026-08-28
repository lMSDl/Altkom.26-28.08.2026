using ConsoleApp;
using DAL.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Models.Relations;
using Services.Interfaces;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.X509Certificates;

IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

ServiceProvider serviceProvider = AppComposition.BuildServiceProvider(configuration);
DatabaseMigrator.Migrate(() => MyContextFactory.ContextWithDependencyInjection(serviceProvider));


CrudDemo.AddUpdateAttach(configuration);
CrudDemo.ReadInclude(configuration);
CrudDemo.Remove(configuration);
CrudDemo.LoadingRelatedData(configuration);


using (var context = MyContextFactory.ContextWithDbContextOptions(configuration)) {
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

using (var scope = serviceProvider.CreateScope())
{
    var people = await scope.ServiceProvider.GetRequiredService<IPeopleService>().GetAllAsync();

    Console.WriteLine();
}


using (var scope = serviceProvider.CreateScope())
{
    var productsService = scope.ServiceProvider.GetRequiredService<ICrudService<Product, int>>();
    var products = await productsService.GetAllAsync();
}

using (var scope = serviceProvider.CreateScope())
{
    var carsService = scope.ServiceProvider.GetRequiredService<ICrudService<Car, int>>();
    var cars = await carsService.GetAllAsync();
}