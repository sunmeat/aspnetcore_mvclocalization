using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using mvc.Repository;
using System.Globalization;

namespace mvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            string? connection = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<StudentContext>(options => options.UseSqlServer(connection));
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IRepository, StudentRepository>();

            // !!!
            builder.Services.AddLocalization(options => options.ResourcesPath = "");

            builder.Services.AddMvc()
                .AddViewLocalization(Microsoft.AspNetCore.Mvc.Razor.LanguageViewLocationExpanderFormat.Suffix) // цей рядок дозволить використовувати локалізовані view-файли
                .AddDataAnnotationsLocalization(); // а цей рядок дозволить локалізувати повідомлення валідації моделей

            // конфігурація локалізації
            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[]
                {
                    new CultureInfo("uk-UA"),
                    new CultureInfo("en-US"),
                    new CultureInfo("fr-FR")
                };

                options.DefaultRequestCulture = new RequestCulture("uk-UA");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;

                // порядок провайдерів важливий! спочатку перевіряється query string, потім cookie
                options.RequestCultureProviders = new List<IRequestCultureProvider>
                { // провайдери - це джерела визначення культури, звідки додаток може отримати інформацію про бажану культуру
                    new QueryStringRequestCultureProvider(), // ?culture=uk-UA
                    new CookieRequestCultureProvider() // cookie
                };
            });

            var app = builder.Build();

            // мідлварь локалізації - перед статичними файлами та маршрутизацією

            using (var scope = app.Services.CreateScope())
            {
                // впровадження було бентежне, тому довелося трохи поналагоджувати та поперевіряти
                var localizer = scope.ServiceProvider.GetRequiredService<IStringLocalizer<Resources.SharedResources>>();
                Console.WriteLine($"=== LOCALIZATION TEST ===");
                Console.WriteLine($"Current culture: {CultureInfo.CurrentCulture.Name}");
                Console.WriteLine($"AppName: {localizer["AppName"]}");
                Console.WriteLine($"AppTitle: {localizer["AppTitle"]}");
                Console.WriteLine($"CreateNewStudent: {localizer["CreateNewStudent"]}");
                Console.WriteLine($"========================");
            }

            app.UseRequestLocalization();

            app.UseStaticFiles();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=Index}/{id?}");

            app.Run();
        }
    }
}