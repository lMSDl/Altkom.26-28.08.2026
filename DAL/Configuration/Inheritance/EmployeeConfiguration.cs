using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration.Inheritance
{
    internal class EmployeeConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Models.Inheritance.Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            //builder.ToTable("Employees");
        }
    }
}
