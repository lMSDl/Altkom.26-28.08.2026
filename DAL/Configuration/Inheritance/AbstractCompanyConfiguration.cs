using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;

namespace DAL.Configuration.Inheritance
{
    public class AbstractCompanyConfiguration : IEntityTypeConfiguration<AbstractCompany>
    {
        public void Configure(EntityTypeBuilder<AbstractCompany> builder)
        {

            builder.ToTable("Companies");
            //Dziedziczenie TPH - Table per Hierarchy - wykorzystuje jedną tabelę do przechowywania wszystkich danych
            //wymaga dodania kolumny dyskryminatora, która będzie przechowywała informację o typie obiektu
            //jest to domyślna strategia dziedziczenia w EF Core

            //możemy zdefiniować kolumnę dyskryminatora, jeśli tego nie zrobimy EF sam ją doda
            builder.HasDiscriminator<int>("Type")
                .HasValue<Company>(1)
                .HasValue<SmallCompany>(2)
                .HasValue<LargeCompany>(3)
                //poinformowanie EF, że występuje więcej wartości dyskryminatorów niż jemu znane - wymusza dodawanie do zapytań filtrowania po dyskryminatorze
                //dzięki temu zamiast błędu otrzymujemy null lub kolekcje bez elementów niewspieranych
                .IsComplete(false);

            //domyślna konfiguracja robiona przez EF Core
            /*builder.HasDiscriminator<string>("Discriminator")
                .HasValue<Company>("Company")
                .HasValue<SmallCompany>("SmallCompany")
                .HasValue<LargeCompany>("LargeCompany")
                .IsComplete(true);*/
        }
    }
}
