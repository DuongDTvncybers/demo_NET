using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Windows.Forms;
using SimpleBankApp.Data;
using SimpleBankApp.Data.Repositories;
using SimpleBankApp.Services.Interfaces;
using SimpleBankApp.Services.Services;
using SimpleBankApp.Services;

namespace SimpleBankApp.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite("Data Source=simplebank.db"));

            // Generic repository mapping
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // Services
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IAccountService, AccountService>();

            // Forms
            services.AddTransient<LoginForm>();
            services.AddTransient<MainForm>();

            var provider = services.BuildServiceProvider();

            // Ensure DB created and seed a demo user if none
            using (var scope = provider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureCreated();

                if (!db.Users.Any())
                {
                    var auth = scope.ServiceProvider.GetRequiredService<IAuthenticationService>();
                    // Create an initial demo user (username: admin, password: password)
                    auth.CreateUserAsync("admin", "password", "Administrator").GetAwaiter().GetResult();
                }
            }

            // Run the login form from the provider
            var login = provider.GetRequiredService<LoginForm>();
            Application.Run(login);
        }
    }
}
