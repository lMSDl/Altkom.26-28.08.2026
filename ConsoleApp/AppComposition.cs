using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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


            services.AddTransient<Services.Interfaces.IPeopleService, DAL.Repository.PeopleRepository>();

            return services.BuildServiceProvider();
        }
    }

}
