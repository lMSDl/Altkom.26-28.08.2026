using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Inheritance;

namespace DAL.Configuration.Inheritance
{
    public class LargeCompanyConfiguration : IEntityTypeConfiguration<LargeCompany>
    {
        public void Configure(EntityTypeBuilder<LargeCompany> builder)
        {
        }
    }
}
