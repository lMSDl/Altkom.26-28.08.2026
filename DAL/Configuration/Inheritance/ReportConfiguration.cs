using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration.Inheritance
{
    internal class ReportConfiguration : IEntityTypeConfiguration<Models.Inheritance.Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
        }
    }
}
