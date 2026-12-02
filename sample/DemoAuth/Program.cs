using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using DemoAuth.Data;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DemoAuth
{
    public class Program
    {
        public static void Main( string[] args )
        {
            var host = CreateHostBuilder( args ).Build();

            // Create the SQLite database and Identity schema on first run.
            using ( var scope = host.Services.CreateScope() )
            {
                scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreated();
            }

            host.Run();
        }

        public static IHostBuilder CreateHostBuilder( string[] args ) =>
            Host.CreateDefaultBuilder( args )
                .ConfigureWebHostDefaults( webBuilder =>
                 {
                     webBuilder.UseStartup<Startup>();
                 } );
    }
}
