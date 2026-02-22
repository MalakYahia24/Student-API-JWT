using Microsoft.EntityFrameworkCore;
using studentApi.Models.Entities;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;
namespace studentApi.Models
{
    public class StudentDBConnect : DbContext
    {
        public DbSet<Student> Students { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Chair> Chair { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<StudentCourses> StudentCourses { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<SysUser> Users { get; set; }

        public DbSet<UserRole> userRoles { get; set; }

        public StudentDBConnect(DbContextOptions<StudentDBConnect> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasOne(x => x.Department).WithMany(x => x.Students).HasForeignKey(x => x.DepartmentID);
            modelBuilder.Entity<Student>().HasOne(x => x.Chair).WithOne(x => x.Student).HasForeignKey<Student>(x => x.ChairId);
            modelBuilder.Entity<StudentCourses>().HasOne(x => x.Student).WithMany(x => x.Courses).HasForeignKey(x => x.StudentId);
            modelBuilder.Entity<StudentCourses>().HasOne(x => x.Course).WithMany(x => x.Students).HasForeignKey(x => x.CourseId);
            modelBuilder.Entity<Department>().HasData(
                new Department() { ID = 1, Name = "DataStructure" },
                new Department() { ID = 1000, Name = "DataAnalysis" });
            modelBuilder.Entity<Chair>().HasData(
                new Chair() { Id = 89, Name = "12Legs" },
                new Chair() { Id = 3000, Name = "10legs" });
        }
    }
}
