
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using System.Data.Entity;
using Newtonsoft.Json;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources (migrated from Web.config)
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    // Configure Newtonsoft.Json settings if needed
                });

            // Add client validation settings from Web.config appSettings
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // Configure global filters if needed
                });

// Configure EntityFramework 6 (not using EF Core's AddDbContext)
            // Connection string will be retrieved from configuration
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            // EntityFramework 6 configuration will be done in application code through DbContext initialization
            // or through the app.OnStarted event below

            // Add application settings from Web.config
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            // Add bundling and minification
            // Note: WebOptimizer is removed as it's not compatible with this project

            // Configure logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();
            // Add NLog if needed (was referenced in Web.config)
            // builder.Logging.AddNLog();

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            // WebOptimizer has been removed as it's not compatible with this project

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Register area routes
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            // Initialize Entity Framework 6 configuration
            app.Lifetime.ApplicationStarted.Register(() => {
                // Here you can set database initializer or other EF6 configuration
                // Example: Database.SetInitializer<YourDbContext>(new CreateDatabaseIfNotExists<YourDbContext>());
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    // Application settings class (migrated from Web.config appSettings)
    public class AppSettings
    {
        public string Environment { get; set; }
        public string ServicesAuthentication { get; set; }
        public string ServicesDatabase { get; set; }
        public string ServicesFileService { get; set; }
        public string ServicesImageValidationService { get; set; }
        public string ServicesLoggingService { get; set; }
        public string AuthenticationCognitoLocalClientId { get; set; }
        public string AuthenticationCognitoAppRunnerClientId { get; set; }
        public string AuthenticationCognitoMetadataAddress { get; set; }
        public string AuthenticationCognitoCognitoDomain { get; set; }
        public string FilesBucketName { get; set; }
        public string FilesCloudFrontDomain { get; set; }
        public bool ClientValidationEnabled { get; set; } = true;
    }

    // Route configuration class (migrated from RouteConfig)
    public static class RouteConfig
    {
        public static void RegisterRoutes(IEndpointRouteBuilder routes)
        {
            routes.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
        }
    }

    // Filter configuration class (migrated from FilterConfig)
    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(IList<IFilterMetadata> filters)
        {
            // Add global filters here
        }
    }
}