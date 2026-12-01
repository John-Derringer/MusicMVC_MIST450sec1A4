using MusicMVC_MIST450sec1A4.Data;
using MusicMVC_MIST450sec1A4.Services;
using Microsoft.EntityFrameworkCore;

namespace MusicMVC_MIST450sec1A4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddHttpClient<NOAAWeatherService>();
            builder.Services.AddScoped<MusicRecommendationsService>();

            // Database connection
            var connectionString = builder.Configuration.GetConnectionString
                ("DefaultConnection");

            builder.Services.AddDbContext<MusicDbContext>(options =>
                options.UseSqlServer(connectionString));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
