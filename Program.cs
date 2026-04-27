using Microsoft.EntityFrameworkCore;
using pharmacy.Data;

namespace pharmacy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews(options =>
            {
                options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Поле є обов’язковим.");
                options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, fieldName) =>
                    $"Некоректне значення для поля «{fieldName}».");
                options.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(value =>
                    "Некоректне значення.");
                options.ModelBindingMessageProvider.SetUnknownValueIsInvalidAccessor(fieldName =>
                    $"Некоректне значення для поля «{fieldName}».");
            });
            builder.Services.AddDbContext<PharmacyDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddSingleton<pharmacy.Services.IOrderStore, pharmacy.Services.InMemoryOrderStore>();
            builder.Services.AddScoped<pharmacy.Services.IMedicineStore, pharmacy.Services.EfMedicineStore>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
                db.Database.EnsureCreated();
                DbInitializer.Seed(db);
            }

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
