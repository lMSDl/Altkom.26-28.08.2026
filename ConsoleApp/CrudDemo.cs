using ConsoleApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Models;
using Models.Relations;

public static class CrudDemo
{
    public static void LoadingRelatedData(IConfiguration configuration)
    {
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
                Cars = new List<Car> { car1, car3 }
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
    }

    public static void Remove(IConfiguration configuration)
    {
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

        using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
        {
            //usuwanie wszystkich osób, których nazwisko zawiera literę "s"
            context.RemoveRange(context.Set<Person>().Where(x => x.LastName.Contains("s")));
            context.SaveChanges();

        }
    }

    public static void ReadInclude(IConfiguration configuration)
    {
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
            var owners = context.Set<Owner>().Include(x => x.Cars).ThenInclude(x => x.Drivers).ToArray();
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
    }

    public static void AddUpdateAttach(IConfiguration configuration)
    {
        using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
        {
            var person = new Person
            {
                Name = "John",
                LastName = "Doe",
                PESEL = 12345678901
            };
            //odwołujemy się do konkretnej tabeli poprzez DBSet<T> zadeklarowany w kontekście
            context.People.Add(person);
            //metoda SaveChanges() zapisuje wszystkie zmiany wprowadzone w kontekście do bazy danych
            context.SaveChanges();

            var product = new Product
            {
                Name = "Sample Product",
                Price = 19.99m
            };
            //odwołujemy się do konkretnej tabeli poprzez generyczną metodę Set<T>()
            context.Set<Product>().Add(product);

            person = new Person
            {
                Name = "Jane",
                LastName = "Smith",
                PESEL = 98765432109
            };

            //odwołujemy się do metody, która automatycznie wybiera odpowiednią tabelę na podstawie typu
            context.Add(person);
            context.SaveChanges();
        }

        var owner = new Owner
        {
            Name = "Bob",
        };

        using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
        {

            //context.Add(owner);

            var car = new Car
            {
                Model = "Toyota",
                Owner = owner
            };

            context.Add(car);

            context.SaveChanges();
        }

        using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
        {
            //attach - przypisuje istniejący obiekt do kontekstu, oznaczając go jako "niezmieniony" (Unchanged).
            //owner posiada Id, z poprzedniego zapisu, więc kontekst traktuje go jako istniejący w bazie danych i nie próbuje go dodać ponownie.
            context.Attach(owner);

            var car = new Car
            {
                Model = "Honda",
                Owner = owner
            };
            //używając Add - kontekst traktuje obiekt owner jako nowy i próbuje go dodać do bazy danych, co prowadzi do konfliktu, jeśli owner już istnieje w bazie danych.
            //rozwiązanie to użycie Attach, które informuje kontekst, że owner już istnieje w bazie danych i nie powinien być dodawany ponownie.
            context.Add(car);
            context.SaveChanges();
        }

        using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
        {
            owner = new Owner
            {
                Name = "Alice",
            };
            //attach działa jak Add jeśli obiekt nie ma wpisanego klucza głównego (Id), w takim przypadku kontekst traktuje obiekt jako nowy i próbuje go dodać do bazy danych.
            context.Attach(owner);

            var car = new Car
            {
                Model = "Opel",
                Owner = owner
            };
            context.Add(car);
            context.SaveChanges();
        }

        using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
        {
            var person = new Person
            {
                Name = "Charlie",
                LastName = "Brown",
                PESEL = 11223344556
            };

            context.Add(person);

            person = new Person
            {
                Name = "David",
                LastName = "Smith",
                PESEL = 22334455667
            };

            context.Add(person);
            context.SaveChanges();

            person.Name = "David Updated";

            //ChangeTracker.Clear() - czyści wszystkie śledzone zmiany w kontekście, co oznacza, że kontekst przestaje śledzić zmiany w obiektach, które zostały wcześniej dodane lub zmodyfikowane.
            //Po wywołaniu tej metody, kontekst nie będzie już wiedział o żadnych zmianach w obiektach, które były wcześniej śledzone.
            context.ChangeTracker.Clear();

            //Entry(person).State = EntityState.Detached - odłącza obiekt person od kontekstu, co oznacza, że kontekst przestaje śledzić zmiany w tym obiekcie.
            //context.Entry(person).State = Microsoft.EntityFrameworkCore.EntityState.Detached;

            var address = new Address
            {
                Street = "123 Main St",
                City = "Anytown",
            };

            context.Add(address);
            //SaveChanges zrobi update dla person i insert dla address mimo, że update na person nie jest nigdzie jawnie wywołany
            //dzieje się tak, ponieważ context obserwuje wszystkie zmiany wprowadzone w obiektach, które zostały dodane do kontekstu (w tym przypadku person), i automatycznie generuje odpowiednie polecenia SQL podczas wywołania SaveChanges().
            context.SaveChanges();
        }


        using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
        {
            var car = new Car { Id = 2 }; //Model ustawiony na null

            //EF nie wymaga, aby obiekt Owner był wcześniej załadowany z bazy danych, jeśli znamy jego klucz główny (Id).
            //Możemy przypisać istniejący obiekt Owner do samochodu, ustawiając jego Id.
            car.Owner = new Owner { Id = 2 };
            context.Attach(car.Owner);

            //update - aktualizuje wszystkie właściwości obiektu, w tym te, które są null, co może prowadzić do nadpisania istniejących wartości w bazie danych.
            context.Update(car);
            //wyłączamy aktualizację właściwości Model, aby nie nadpisywać istniejącej wartości w bazie danych na null
            context.Entry(car).Property(x => x.Model).IsModified = false;
            context.SaveChanges();
        }
    }
}