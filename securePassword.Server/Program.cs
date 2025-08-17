using Microsoft.EntityFrameworkCore;
using securePassword.Server.Data;

namespace securePassword.Server
{
    public class Program
    {
        private const string CorsPolicyName = "_myAllowSpecificOrigins";

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            ConfigureServices(builder.Services, builder.Configuration);
            var app = builder.Build();
            ConfigureMiddleware(app);

            app.Run();
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Configure DbContext with SQL Server
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Add Controllers and Swagger
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            // Configure CORS to allow Angular dev server and SPA proxy origins
            services.AddCors(options =>
            {
                options.AddPolicy(CorsPolicyName, policy =>
                {
                    policy.WithOrigins(
                            "http://localhost:4200",
                            "https://localhost:4200",
                            "http://127.0.0.1:50233",
                            "https://127.0.0.1:50233"
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
        }

        private static void ConfigureMiddleware(WebApplication app)
        {
            // Enable CORS early
            app.UseCors(CorsPolicyName);

            // Serve Angular static files if hosted by .NET
            app.UseDefaultFiles();
            app.UseStaticFiles();

            // Enable Swagger UI in development environment
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // Add Authorization middleware (if you have auth configured)
            app.UseAuthorization();

            app.MapControllers();

            // SPA fallback to Angular's index.html
            app.MapFallbackToFile("/index.html");
        }
    }
}
