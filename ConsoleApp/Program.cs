using ConsoleApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Models.Relations;

IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

ServiceProvider serviceProvider = AppComposition.BuildServiceProvider(configuration);
DatabaseMigrator.Migrate(() => MyContextFactory.ContextWithDependencyInjection(serviceProvider));


CrudDemo.AddUpdateAttach(configuration);

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    //ToArray() / ToList() - wykonuje zapytanie do bazy danych i pobiera wszystkie rekordy z tabeli People
    var people = context.People.ToArray();
}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    //pobieramy właścicieli, ale ich samochody nie są pobierane, ponieważ nie używamy metody Include()
    var owners = context.Set<Owner>().ToArray();
}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    //pobranie właścicieli wraz z ich samochodami, dzięki użyciu metody Include()
    var owners = context.Set<Owner>().Include(x => x.Cars).ToArray();
}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    //właściciele mają wpięte samochody ponieważ domyślnie EF wiąże relacje w obębie jednego kontekstu
    var owners = context.Set<Owner>().ToArray();
    var cars = context.Set<Car>().ToArray();
}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    //przeszukujemy kolekcję właścicieli i pobieramy tylko tych, których imię zaczyna się na literę "A", wraz z ich samochodami
    var owners = context.Set<Owner>().Where(x => x.Name.StartsWith("A")).Include(x => x.Cars).ToArray();
}