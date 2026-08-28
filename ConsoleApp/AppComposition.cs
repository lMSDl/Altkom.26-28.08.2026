using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Models;
using Models.Relations;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp
{
    internal static class AppComposition
    {
        public static ServiceProvider BuildServiceProvider(IConfiguration configuration)
        {
            var services = new ServiceCollection();

            services.AddDbContext<MyContext>(options => options
                .UseSqlServer(configuration.GetConnectionString("MyContextString"))
                .LogTo(Console.WriteLine, LogLevel.Information));


            services.AddTransient<Services.Interfaces.IPeopleService, DAL.Repository.PeopleGenericRepository>();
            services.AddTransient<ICrudService<Product, int>>(x => new DAL.Repository.CrudRepository<Product, int>(x.GetRequiredService<MyContext>(), p => p.ProductId, (p, id) => p.ProductId = id));
            services.AddTransient<ICrudService<Car, int>>(x => new DAL.Repository.CrudRepository<Car, int>(x.GetRequiredService<MyContext>(), p => p.Id, (p, id) => p.Id = id));

            return services.BuildServiceProvider();
        }
    }

}
