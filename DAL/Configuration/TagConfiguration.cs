using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration
{
    internal class TagConfiguration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            builder.HasNoKey();

            //kolumna obliczana w bazie danych, która zwraca aktualną datę i czas
            //stored nie może być użyty, ponieważ SQL Server nie pozwala na użycie funkcji GETDATE() w kolumnie obliczanej przechowywanej
            //Property<DateTime>("Time") - shadow property
            builder.Property<DateTime>("Time").HasComputedColumnSql("GETDATE()");
        }
    }
}
