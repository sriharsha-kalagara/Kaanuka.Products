using Serilog;

namespace Kaanuka.Products.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //var connectionString = builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];

            //builder.Services.AddOpenTelemetry()
            //    .UseAzureMonitorExporter(options =>
            //    {
            //        options.ConnectionString = connectionString;
            //    });

            var log = new LoggerConfiguration().CreateLogger();

            // Sets Serilog as the logging provider    
            builder.Host.UseSerilog((context, services, configuration) =>
                configuration.ReadFrom.Configuration(context.Configuration)
            );

            Startup startup = new();

            startup.ConfigureServices(builder.Services);

            var app = builder.Build();

            startup.Configure(app, app.Environment);

            app.Run();
        }
    }
}
