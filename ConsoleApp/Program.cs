using ConsoleApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Models.Relations;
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


using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    var car1 = new Car
    {
        Model = "Toyota",
        Registration = new Registration
        {
            Number = "ABC123",
        }
    };
    var car2 = new Car
    {
        Model = "Honda",
        Registration = new Registration
        {
            Number = "ZXC123",
        }
    };
    var car3 = new Car
    {
        Model = "Ford",
        Registration = new Registration
        {
            Number = "QWE123",
        }
    };

    var owner1 = new Owner
    {
        Name = "Tom",
        Cars = new List<Car> { car1, car3}
    };
    var owner2 = new Owner
    {
        Name = "Eddy",
        Cars = new List<Car> { car2 }
    };

    var driver = new Driver
    {
        Name = "Lisa",
        Cars = new List<Car> { car2 }
    };
    var driver2 = new Driver
    {
        Name = "John",
        Cars = new List<Car> { car2, car3, car1 }
    };

    context.AddRange(owner1, owner2, driver, driver2);

    context.SaveChanges();
}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    Console.Clear();
    //Eager loagin - pobieranie powiązanych danych w jednym zapytaniu
    //AsSplitQuery - próbuje rozdzielić zapytanie na kilka zapytań
    var cars = context.Set<Car>().AsSplitQuery().Where(x => (x.Id % 2) == 0).Include(x => x.Registration).Include(x => x.Owner).ThenInclude(x => x.Cars).Include(x => x.Drivers).ThenInclude(x => x.Cars).ToList();
}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    //Explicit loding - pobieranie powiązanych danych w osobnych zapytaniach
    var cars = context.Set<Car>().Where(x => (x.Id % 2) == 0).ToArray();
    var carIds = cars.Select(x => x.Id).ToArray();
    //Wczytanie powiązanych danych dla wszystkich samochodów 
    context.Set<Registration>().Where(x => carIds.Contains(x.Car.Id)).Load();
    context.Set<Owner>().Where(x => x.Cars.Any(c => carIds.Contains(c.Id))).Load();
    context.Set<Driver>().Where(x => x.Cars.Any(c => carIds.Contains(c.Id))).Load();
}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    //Explicit loding
    var car = context.Set<Car>().Where(x => x.Id == 2).Single();
    //wczytywanie powiązanych danych dla konkretnego samochodu
    context.Entry(car).Collection(x => x.Drivers).Load();
    context.Entry(car).Reference(x => x.Owner).Load();
    context.Entry(car).Reference(x => x.Registration).Load();
}