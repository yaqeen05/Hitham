using Hitham.Data;
using Hitham.Models;
using Hitham.Options;
using Hitham.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Serilog;

namespace Hitham
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            //log /
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger();


            builder.Host.UseSerilog();

            //for upload qfiles
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.Commercial;

            // Database connection setup
            builder.Services.AddDbContext<ApplicationDBContext>(options =>
            {
                string connectionString = builder.Configuration.GetConnectionString("Main_Hitham")!;
                options.UseSqlServer(connectionString);
            });

          
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            // Identity configuration setup (only call AddIdentity once)
            builder.Services.AddIdentity<UserModel, IdentityRole<long>>(
                options =>
                {
                    // SignIn options
                    options.SignIn.RequireConfirmedAccount = false;
                    options.SignIn.RequireConfirmedPhoneNumber = false;
                    options.SignIn.RequireConfirmedEmail = true;

                    // Password settings
                    options.Password.RequireDigit = false;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = true;
                    options.Password.RequiredLength = 6;
                    options.Password.RequiredUniqueChars = 2;

                    // Default User settings
                    options.User.AllowedUserNameCharacters =
                        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+ ";
                    options.User.RequireUniqueEmail = true;

                    // Lockout options
                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = new TimeSpan(0, 5, 0);
                }
            )
            .AddDefaultTokenProviders()
            .AddEntityFrameworkStores<ApplicationDBContext>();

            builder.Services.AddScoped<ApplicationUserManager>();
            builder.Services.AddScoped<NotificationService>();
            builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("SMTP"));
            builder.Services.AddTransient<Hitham.Services.EmailSender>();
            builder.Services.Configure<UploadOptions>(builder.Configuration.GetSection("Upload"));
            builder.Services.AddScoped<IUploadService, UploadService>();



            // Add controllers with views (for MVC)
            builder.Services.AddControllersWithViews()
                .AddViewOptions(options =>
                {
                    options.HtmlHelperOptions.ClientValidationEnabled = true;
                })
                .AddDataAnnotationsLocalization();

            builder.Services.AddRazorPages();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");


            app.MapRazorPages();

            // ****************************    run this code once
            //// Initialize seed data
            //using (var scope = app.Services.CreateScope())
            //{
            //    SeedData.Initialize(scope.ServiceProvider).Wait();
            //}


            app.Run();
        }
    }
}
