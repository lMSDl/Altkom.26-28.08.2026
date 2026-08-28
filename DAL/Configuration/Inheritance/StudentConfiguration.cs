using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration.Inheritance
{
    internal class StudentConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Models.Inheritance.Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            //builder.ToTable("Students");
        }
    }
}
