using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class MyContext : DbContext
    {

        public MyContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        private readonly string? _connectionString;

        public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            if (!optionsBuilder.IsConfigured && !string.IsNullOrEmpty(_connectionString))
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }
    }
}
