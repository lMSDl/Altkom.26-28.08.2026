using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration.Inheritance
{
    internal class FormConfiguration : IEntityTypeConfiguration<Models.Inheritance.Form>
    {
        public void Configure(EntityTypeBuilder<Form> builder)
        {
        }
    }
}
