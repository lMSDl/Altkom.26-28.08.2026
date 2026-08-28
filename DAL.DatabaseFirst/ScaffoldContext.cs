using System;
using System.Collections.Generic;
using DAL.DatabaseFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.DatabaseFirst;

public partial class ScaffoldContext : DbContext
{
    public ScaffoldContext()
    {
    }

    public ScaffoldContext(DbContextOptions<ScaffoldContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<Animal> Animals { get; set; }

    public virtual DbSet<Car> Cars { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<Educator> Educators { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Form> Forms { get; set; }

    public virtual DbSet<Localization> Localizations { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Owner> Owners { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Registration> Registrations { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Tag> Tags { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<YearReport> YearReports { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(local);Database=EF;Integrated Security=True;Trust server certificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>(entity =>
        {
            entity.HasKey(e => e.Key);

            entity.ToTable("Animal");
        });

        modelBuilder.Entity<Car>(entity =>
        {
            entity.ToTable("Car");

            entity.HasIndex(e => e.OwnerId, "IX_Car_OwnerId");

            entity.HasOne(d => d.Owner).WithMany(p => p.Cars).HasForeignKey(d => d.OwnerId);

            entity.HasMany(d => d.Drivers).WithMany(p => p.Cars)
                .UsingEntity<Dictionary<string, object>>(
                    "CarDriverRelation",
                    r => r.HasOne<Driver>().WithMany()
                        .HasForeignKey("DriversId")
                        .HasConstraintName("FK_CarDriver_Driver_DriversId"),
                    l => l.HasOne<Car>().WithMany()
                        .HasForeignKey("CarsId")
                        .HasConstraintName("FK_CarDriver_Car_CarsId"),
                    j =>
                    {
                        j.HasKey("CarsId", "DriversId").HasName("PK_CarDriver");
                        j.ToTable("CarDriverRelation");
                        j.HasIndex(new[] { "DriversId" }, "IX_CarDriver_DriversId");
                    });
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.ToTable("Driver");
        });

        modelBuilder.Entity<Educator>(entity =>
        {
            entity.ToTable("Educator");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Educator).HasForeignKey<Educator>(d => d.Id);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employee");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Employee).HasForeignKey<Employee>(d => d.Id);
        });

        modelBuilder.Entity<Form>(entity =>
        {
            entity.ToTable("Form");

            entity.Property(e => e.Id).HasDefaultValueSql("(NEXT VALUE FOR [DocumentSequence])");
        });

        modelBuilder.Entity<Localization>(entity =>
        {
            entity.HasKey(e => new { e.Longitude, e.Latitude });

            entity.ToTable("Localization");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Order");

            entity.Property(e => e.OrderDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Owner>(entity =>
        {
            entity.ToTable("Owner");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasIndex(e => e.AddressId, "IX_People_AddressId");

            entity.HasIndex(e => e.FirstName, "IX_People_FirstName");

            entity.HasIndex(e => new { e.FirstName, e.LastName }, "IX_People_FirstName_LastName")
                .IsUnique()
                .HasFilter("([FirstName] IS NOT NULL)");

            entity.Property(e => e.Pesel)
                .HasColumnType("decimal(11, 0)")
                .HasColumnName("PESEL");

            entity.HasOne(d => d.Address).WithMany(p => p.People).HasForeignKey(d => d.AddressId);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(e => new { e.ProductName, e.Price }, "IX_Product_Name_Price");

            entity.HasIndex(e => e.OrderId, "IX_Products_OrderId");

            entity.HasIndex(e => e.ProductName, "IX_Products_ProductName")
                .IsUnique()
                .HasFilter("([ProductName] IS NOT NULL)");

            entity.Property(e => e.Description).HasDefaultValue("None");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ProductInfo)
                .HasMaxLength(35)
                .HasComputedColumnSql("(([ProductName]+' ')+CONVERT([nvarchar](10),[Price]))", true);
            entity.Property(e => e.ProductName).HasMaxLength(24);

            entity.HasOne(d => d.Order).WithMany(p => p.Products).HasForeignKey(d => d.OrderId);
        });

        modelBuilder.Entity<Registration>(entity =>
        {
            entity.ToTable("Registration");

            entity.HasIndex(e => e.CarId, "IX_Registration_CarId").IsUnique();

            entity.HasOne(d => d.Car).WithOne(p => p.Registration)
                .HasForeignKey<Registration>(d => d.CarId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.ToTable("Report");

            entity.Property(e => e.Id).HasDefaultValueSql("(NEXT VALUE FOR [DocumentSequence])");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Student).HasForeignKey<Student>(d => d.Id);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Tag");

            entity.Property(e => e.Time)
                .HasComputedColumnSql("(getdate())", false)
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.ToTable("Unit");
        });

        modelBuilder.Entity<YearReport>(entity =>
        {
            entity.ToTable("YearReport");

            entity.Property(e => e.Id).HasDefaultValueSql("(NEXT VALUE FOR [DocumentSequence])");
        });
        modelBuilder.HasSequence("DocumentSequence");

        OnModelCreatingPartial(modelBuilder);
    }


    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
