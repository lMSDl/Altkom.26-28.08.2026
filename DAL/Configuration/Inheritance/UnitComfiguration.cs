using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration.Inheritance
{
    internal class UnitConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Unit>
    {
        public void Configure(EntityTypeBuilder<Unit> builder)
        {
            //ustawia strategię mapowania TPT (Table per Type) - każda klasa dziedzicząca ma swoją tabelę.
            //Dane w tabelach nie są duplikowane, a relacje między tabelami są zachowywane.
            //alternatywa dla ustawiania ToTable w każdej konfiguracji klas dziedziczących
            builder.UseTptMappingStrategy();
        }
    }
}
