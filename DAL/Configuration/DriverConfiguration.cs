using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Relations;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration
{
    internal class DriverConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Models.Relations.Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> builder)
        {
        }
    }
}
