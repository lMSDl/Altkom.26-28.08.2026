using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;

namespace DAL.Configuration.Inheritance
{
    public class SmallCompanyConfiguration : IEntityTypeConfiguration<SmallCompany>
    {
        public void Configure(EntityTypeBuilder<SmallCompany> builder)
        {
        }
    }
}
