
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Web;
using NLog;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();

                try
                {
                    var builder = WebApplication.CreateBuilder(args);

                    // Configure NLog for Dependency Injection
                    builder.Logging.ClearProviders();
                    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
                    builder.Host.UseNLog();

                    // Store configuration in static ConfigurationManager
                    ConfigurationManager.Configuration = builder.Configuration;

                    // Configure connection strings
                    var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection")
                        ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

                    // Add services to the container (formerly ConfigureServices)
                    builder.Services.AddControllersWithViews();
                    //Added Services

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

                    // Global exception handling middleware
                    app.Use(async (context, next) =>
                    {
                        try
                        {
                            await next();
                        }
                        catch (Exception ex)
                        {
                            var loggerInstance = context.RequestServices.GetRequiredService<ILogger<Program>>();
                            loggerInstance.LogError(ex, "Unhandled exception occurred");
                            throw;
                        }
                    });

                    app.UseHttpsRedirection();
                    app.UseStaticFiles();

                    //Added Middleware

                    app.UseRouting();

                    app.UseAuthorization();

                    app.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");

                    app.Run();
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "Stopped program because of exception");
                    throw;
                }
                finally
                {
                    NLog.LogManager.Shutdown();
                }
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }