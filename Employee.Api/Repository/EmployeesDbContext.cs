using Employees.Api.Entity;
using Microsoft.EntityFrameworkCore;

namespace Employees.Api.Repository
{
    public partial class EmployeesDbContext : DbContext
    {
        public EmployeesDbContext(DbContextOptions<EmployeesDbContext> options)
          : base(options)
        {
        }

        public virtual DbSet<Employee> Employees { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Address).HasMaxLength(100);
                entity.HasIndex(e => e.AdharNo).IsUnique();
                entity.HasIndex(e => e.MobileNo).IsUnique();

                //Seed Data
                entity.HasData(
                    new Employee
                    {
                        Id = 1,
                        FirstName = "Rahul",
                        LastName = "Sharma",
                        Email = "rahul.sharma@example.com",
                        MobileNo = 9876543210,
                        AdharNo = 123456789012,
                        Address = "New Delhi, India",
                        IsDeleted = false
                    },
                    new Employee
                    {
                        Id = 2,
                        FirstName = "Sneha",
                        LastName = "Patel",
                        Email = "sneha.patel@example.com",
                        MobileNo = 9123456780,
                        AdharNo = 234567890123,
                        Address = "Ahmedabad, Gujarat",
                        IsDeleted = false
                    },
                    new Employee
                    {
                        Id = 3,
                        FirstName = "Amit",
                        LastName = "Verma",
                        Email = "amit.verma@example.com",
                        MobileNo = 9988776655,
                        AdharNo = 345678901234,
                        Address = "Lucknow, Uttar Pradesh",
                        IsDeleted = false
                    }
                );

            });
            OnModelCreatingPartial(modelBuilder);

            base.OnModelCreating(modelBuilder);

        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    }
}
