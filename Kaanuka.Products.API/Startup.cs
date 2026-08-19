using Kaanuka.Products.API.Middleware;
using Wolverine;
using Wolverine.FluentValidation;
using Wolverine.Http;

namespace Kaanuka.Products.API
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {

            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.AddControllers()
                .ConfigureApiBehaviorOptions(v =>
                {
                    v.SuppressModelStateInvalidFilter = true;
                }); 
            

            services.AddOpenApi();

            services.AddEndpointsApiExplorer();

            services.AddAuthentication();

            services.AddAuthorization();

            services.AddAntiforgery();

            services.AddCors();

            services.AddHealthChecks();

            services.AddRouting();

            services.AddWolverineHttp();

            services.AddProblemDetails();

            services.AddWolverine(opts =>
            {
                opts.UseRuntimeCompilation();
                opts.Discovery.IncludeAssembly(typeof(Program).Assembly);

            });

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
                {
                    Title = "Kaanuka.API",
                    Version = "v1"
                });
            });
        }

        public void Configure(WebApplication app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseSwagger();

            app.UseSwaggerUI(c => c.
            SwaggerEndpoint("/swagger/v1/swagger.json",
            "Kaanuka.API v1"));

            app.UseHttpsRedirection();


            app.UseRouting();

            app.UseAuthorization();

            app.MapControllers();
        }
    }
}
