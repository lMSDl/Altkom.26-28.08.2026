using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models;

namespace DAL.Configuration
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.Property(x => x.Price).HasPrecision(10,2);
            builder.Property(x => x.Name).HasColumnName("ProductName").IsRequired(false).HasMaxLength(24);

            builder.HasIndex(x => x.Name).IsUnique() //tworzymy index na kolumnie Name i ustawiamy go jako unikalny
                .IncludeProperties(x => x.Price); //załączamy kolumnę Price do indexu, aby przyspieszyć zapytania 
            builder.HasIndex(x => new {x.Name, x.Price}) //tworzymy index na kolumnach Name i Price
                .HasDatabaseName("IX_Product_Name_Price");

            //ustawienie kolumny obliczanej ProductInfo, która łączy wartości kolumn ProductName i Price w jeden ciąg znaków
            //stored: true oznacza, że wartość kolumny obliczanej będzie przechowywana w bazie danych, a nie obliczana przy każdym odczycie
            builder.Property(x => x.ProductInfo).HasComputedColumnSql("[ProductName] + ' ' + CAST([Price] AS NVARCHAR(10))", stored: true);

            builder.Property(x => x.Description).HasDefaultValue("None") //ustawiamy wartość domyślną dla kolumny Description na "None"
                .ValueGeneratedOnAdd(); //informuje EF aby pominął ustawianie wartości dla kolumny Description podczas dodawania nowego rekordu, jeśli nie zostanie podana wartość. W takim przypadku zostanie użyta wartość domyślna "None".
        }
    }
}
