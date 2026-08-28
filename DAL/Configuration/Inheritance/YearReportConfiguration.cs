using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration.Inheritance
{
    internal class YearReportConfiguration : IEntityTypeConfiguration<Models.Inheritance.YearReport>
    {
        public void Configure(EntityTypeBuilder<YearReport> builder)
        {
        }
    }
}
