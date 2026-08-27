using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration
{
    internal class OwnerConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Models.Relations.Owner>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Models.Relations.Owner> builder)
        {

            //builder.HasMany(x => x.Cars).WithOne(x => x.Owner);
        }
    }
}
