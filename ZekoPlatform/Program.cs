
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ZekoPlatform.Models;
using ZekoPlatform.Reposatory;
using ZekoPlatform.Repository;
using ZekoPlatform.Reprosatory;
using ZekoPlatform.ViewModels;

namespace ZekoPlatform
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<DataBase>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure();
                    });
            });

            // Configure Identity
            builder.Services.AddIdentity<Accounts, IdentityRole>()
                .AddEntityFrameworkStores<DataBase>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Authentication/Login";
            });


            // Repository
            builder.Services.AddScoped<IAccountRepository, AccountRepository>();
            builder.Services.AddScoped<IExamsRepository, ExamsRepository>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Authentication must come before Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
