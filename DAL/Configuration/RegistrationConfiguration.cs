using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration
{
    internal class RegistrationConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Models.Relations.Registration>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Models.Relations.Registration> builder)
        {
        }
    }
}
