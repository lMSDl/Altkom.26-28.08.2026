using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp
{
    internal static class DatabaseMigrator
    {
        public static void Migrate<TContext>(Func<TContext> contextFactory)
            where TContext : DbContext
        {
            using var context = contextFactory();
            //context.Database.EnsureDeleted();
            //context.Database.EnsureCreated();
            context.Database.Migrate();
        }
    }
}
