using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Automatic_Exam_Timetable_Generation.Data.Entities;

namespace Automatic_Exam_Timetable_Generation.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Entities.Date> Dates { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed the Admin role
            var adminRoleId = Guid.NewGuid().ToString(); // Generate a new Guid for the Admin role Id
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = adminRoleId, // Use the generated Guid here
                Name = "Admin",
                NormalizedName = "ADMIN"
            });

            // Seed the Admin user
            var hasher = new PasswordHasher<IdentityUser>();
            var adminUser = new IdentityUser
            {
                Id = "1000", // Generate a new Guid for the Admin user Id
                UserName = "admin@example.com",
                NormalizedUserName = "ADMIN@EXAMPLE.COM",
                Email = "admin@example.com",
                NormalizedEmail = "ADMIN@EXAMPLE.COM",
                EmailConfirmed = true,
                PasswordHash = hasher.HashPassword(null, "AdminPassword123!") // Use a strong password in production
            };

            builder.Entity<IdentityUser>().HasData(adminUser);

            // Assign the Admin role to the Admin user
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                UserId = adminUser.Id, // Use the Admin user Id here
                RoleId = adminRoleId // Use the actual Admin role Id here
            });







            //Configure Student entity
            builder.Entity<Student>()
           .HasOne<IdentityUser>(s => s.User)
           .WithOne()
           .HasForeignKey<Student>(s => s.UserId);


            // Configure Course entity
            builder.Entity<Course>()
                .Property(c => c.Name).HasColumnType("VARCHAR")
                .IsRequired();



            builder.Entity<Course>()
                .HasOne(c => c.Date).WithMany(d => d.Courses).HasForeignKey(c => c.DateId).IsRequired(false).OnDelete(DeleteBehavior.Cascade);


            //Configure Enrollment entity

            builder.Entity<Enrollment>()
                .HasKey(e => new { e.StudentId, e.CourseId });


            builder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .IsRequired();


            builder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .IsRequired();


        }


    }
}
