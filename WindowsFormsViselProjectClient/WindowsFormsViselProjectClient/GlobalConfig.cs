using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace WindowsFormsViselProjectClient
{
    public static class GlobalConfig
    {
        public static IConfiguration Configuration { get; private set; }

        static GlobalConfig()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();
        }

        public static string Email => Configuration["EmailSettings:Email"];
        public static string Password => Configuration["EmailSettings:Password"];
        public static string DBConnectionString => Configuration["Data:ConnectToDB"];
    }
}
