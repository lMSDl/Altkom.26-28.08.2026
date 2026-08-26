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

        }
    }
}
