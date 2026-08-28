using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration.Inheritance
{
    internal class EducatorConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Models.Inheritance.Educator>
    {
        public void Configure(EntityTypeBuilder<Educator> builder)
        {
            //builder.ToTable("Educators");
        }
    }
}
