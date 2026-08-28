using ConsoleApp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Models.Inheritance;

IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

ServiceProvider serviceProvider = AppComposition.BuildServiceProvider(configuration);
DatabaseMigrator.Migrate(() => MyContextFactory.ContextWithDependencyInjection(serviceProvider));


CrudDemo.AddUpdateAttach(configuration);
CrudDemo.ReadInclude(configuration);
CrudDemo.Remove(configuration);
CrudDemo.LoadingRelatedData(configuration);

var repositories = new Repositories(serviceProvider, configuration);
await repositories.RunAsync();


using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    for (int i = 0; i < 10; i++)
    {
        var company = new Company { Name = $"Company {i}", IsActive = Random.Shared.Next() % 2 == 0, Address = $"Address {i}" };
        var smallCompany = new SmallCompany { Name = $"Small Company {i}", Owner = $"Owner {i}", NumberOfEmployees = i * 10 };
        var largeCompany = new LargeCompany { Name = $"Large Company {i}", Owner = $"Owner {i}", CoOwner = $"CoOwner {i}", NumberOfDepartments = i, NumberOfEmployees = i * 10 };
        context.Add(company);
        context.Add(smallCompany);
        context.Add(largeCompany);
    }
    context.SaveChanges();
}


using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    var companies = context.Set<Company>().ToList();

    var smallCompanies = context.Set<SmallCompany>().ToList();

    var largeCompanies = context.Set<LargeCompany>().ToList();

    var allCompanies = context.Set<AbstractCompany>().ToList();

}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    for(int i = 0; i < 10; i++)
    {
        var employee = new Employee { Name = $"Employee {i}", Position = $"Position {i}", Age = i * 2 };
        var educator = new Educator { Name = $"Educator {i}", Position = $"Position {i}", Salary = i * 1000 , Specialization = $"Specialization {i}", Age = i * 2 };
        var student = new Student { Name = $"Student {i}", IndexNumber = i*123, Age = i * 2 };
        context.Add(employee);
        context.Add(educator);
        context.Add(student);
    }
    context.SaveChanges();
}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    var employees = context.Set<Employee>().ToList();
    var educators = context.Set<Educator>().ToList();
    var students = context.Set<Student>().ToList();
    var allPersons = context.Set<Unit>().ToList();
}



using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    for (int i = 0; i < 10; i++)
    {
        var form = new Form { DateTime = DateTime.Now.AddDays(i), FormType = $"FormType {i}" };
        var report = new Report { DateTime = DateTime.Now.AddDays(i), Author = $"Author {i}" , Title = $"Title {i}" };
        var yearReport = new YearReport { DateTime = DateTime.Now.AddDays(i), Author = $"Author {i}", Title = $"Title {i}", Year = 2000 + i };
        context.Add(form);
        context.Add(report);
        context.Add(yearReport);
    }
    context.SaveChanges();
}

using (var context = MyContextFactory.ContextWithDbContextOptions(configuration))
{
    var forms = context.Set<Form>().ToList();
    var reports = context.Set<Report>().ToList();
    var yearReports = context.Set<YearReport>().ToList();
    var allDocuments = context.Set<Document>().ToList();

}