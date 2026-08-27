using ConsoleApp;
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
CrudDemo.ReadInclude(configuration);


using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    // find wyszukuje po kluczu głównym, w tym przypadku po Id, który jest równy 1
    var person = context.People.Find(1);

    //możemy usunąć wcześniej pobrany obiekt z kontekstu, a następnie zapisać zmiany w bazie danych
    context.Remove(person);
    context.SaveChanges();

}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    var person = new Person { Id = 3 };
    //jednak do usuwania niezbędne jest tylko ustawienie klucza głównego, a nie pobieranie całego obiektu z bazy danych
    context.Remove(person);
    context.SaveChanges();

}

using(var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    //usuwanie wszystkich osób, których nazwisko zawiera literę "s"
    context.RemoveRange(context.Set<Person>().Where(x => x.LastName.Contains("s")));
    context.SaveChanges();

}