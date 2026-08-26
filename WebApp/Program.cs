using DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextPool<MyContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("MSSQL"))
.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information));

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MyContext>();
    context.Database.EnsureCreated();
}

app.MapGet("/", () => "Hello World!");

app.Run();
