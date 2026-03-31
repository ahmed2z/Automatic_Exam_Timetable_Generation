using Automatic_Exam_Timetable_Generation.Data;
using Automatic_Exam_Timetable_Generation.JsonAdapter;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json;

namespace Automatic_Exam_Timetable_Generation
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("default");

            // Add services to the container.



            builder.Services.AddCors(Options =>
            {
                Options.AddPolicy("MyPolicy", Options =>
                {
                    Options.AllowAnyHeader().
                    AllowAnyMethod()
                    .AllowAnyOrigin();
                });
            });



            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))

                    };
                });


            builder.Services.AddDbContext<AppDbContext>(
               options => options.UseSqlServer(connectionString)
            );

            builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                // Configure identity options here
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 0;
            }).AddEntityFrameworkStores<AppDbContext>()
             .AddDefaultTokenProviders();


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("MyPolicy");


            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();



            //...................................................................................

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
                var context = services.GetRequiredService<AppDbContext>();
                await EnsureRolesAsync(roleManager);

                // Check if there are any users with the role "Student"
                var students = await userManager.GetUsersInRoleAsync("Student");
                // Read the JSON file and seed the database
                if (!students.Any() && !context.Students.Any() && !context.Courses.Any() && !context.Enrollments.Any())
                {
                    var jsonString = await File.ReadAllTextAsync("Data2.json");
                    var data = JsonSerializer.Deserialize<SeedModel>(jsonString);

                    foreach (var user in data.Users)
                    {
                        var identityUser = new IdentityUser { UserName = user.UserName, Email = user.Email, Id = user.Id };
                        await userManager.CreateAsync(identityUser, "Password123!");
                        await userManager.AddToRoleAsync(identityUser, "Student");
                        data.Students.First(s => s.UserId == user.Id).UserId = identityUser.Id;
                    }

                    context.Students.AddRange(data.Students);
                    context.Courses.AddRange(data.Courses);
                    context.Enrollments.AddRange(data.Enrollments);
                    context.SaveChanges();
                }

                await AddRoleStudent(context, userManager);
            }


            //..................................................................................
            // uncomment it if you want to delete database

            //using (var scope = app.Services.CreateScope())
            //{
            //    var services = scope.ServiceProvider;
            //    var context = services.GetRequiredService<AppDbContext>();

            //    context.Database.EnsureDeleted();

            //}

            //..................................................................................



            app.Run();
        }






        private static async Task AddRoleStudent(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            var students = context.Students.ToList();
            foreach (var student in students)
            {
                var user = await userManager.FindByIdAsync(student.UserId);
                if (user != null)
                {
                    var hasStudentRole = await userManager.IsInRoleAsync(user, "Student");
                    if (!hasStudentRole)
                    {
                        await userManager.AddToRoleAsync(user, "Student");
                    }
                }
            }
        }




        private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("Student"))
            {
                await roleManager.CreateAsync(new IdentityRole("Student"));
            }
        }




    }
}

