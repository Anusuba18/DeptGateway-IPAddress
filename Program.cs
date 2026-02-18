using Ocelot.DependencyInjection;
using Ocelot.Middleware;

namespace DeptGateway
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

            builder.Services.AddOcelot();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular",
                    policy => policy
                    .WithOrigins("http://localhost:4200")
                    .AllowAnyMethod()
                    .AllowAnyHeader());
            });


            var app = builder.Build();
            app.UseCors("AllowAngular");
            app.MapGet("/", () => "Hello World!");
            await app.UseOcelot();
            app.Run();
        }
    }
}
