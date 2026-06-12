using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PublicApp.Core.Interfaces;
using PublicApp.Infrastructure.Data;
using PublicApp.Infrastructure.Repositories;
using PublicApp.Services;
using PublicApp.Application.Services;
namespace PublicApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
           
            builder.Services.AddControllers(); 

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddHttpClient<PluginService>(); //Plugins

            //Inloggning
            builder.Services.AddDefaultIdentity<PublicApp.Core.Models.ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
     .AddEntityFrameworkStores<ApplicationDbContext>(); ;
           
            builder.Services.AddScoped<IPageRepository, PageRepository>();
            builder.Services.AddScoped<IPageService, PageService>(); //Dependency injection

            var app = builder.Build();

            //Bestämmer hur HTTP anrop ska ske steg för steg.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllers();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
