using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.DatabaseFirst
{
    public partial class ScaffoldContext
    {
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            Console.WriteLine("Hello world!");
        }
    }
}
