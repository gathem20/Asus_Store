using Asus.Data;
using dotenv.net;
using Microsoft.EntityFrameworkCore;

namespace Asus
{
    public class Program
    {
        public static void Main(string[] args)
        {
            DotEnv.Load(new DotEnvOptions(probeForEnv: true , probeLevelsToSearch: 6));


            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AsusDbContext>(options =>
              options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            Console.WriteLine("CS = " + builder.Configuration.GetConnectionString("DefaultConnection"));
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
