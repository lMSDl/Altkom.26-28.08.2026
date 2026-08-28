using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;

namespace DAL.Configuration.Inheritance
{
    internal class DocumentConfiguration : IEntityTypeConfiguration<Models.Inheritance.Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            //włączenie strategii mapowania TPC (Table Per Concrete class) dla dziedziczenia w Entity Framework Core
            //każda klasa ma osobną pełną tabelę w bazie danych, co pozwala na lepszą wydajność i elastyczność w przypadku złożonych hierarchii dziedziczenia.
            builder.UseTpcMappingStrategy();
        }
    }
}
