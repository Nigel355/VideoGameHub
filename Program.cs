using VideoGameHub.Data;
using Microsoft.EntityFrameworkCore;
using VideoGameHub.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");



using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    context.Database.Migrate();

    if (!context.Generos.Any())
    {
        context.Generos.AddRange(
            new Genero { Nombre = "Acción" },
            new Genero { Nombre = "RPG" },
            new Genero { Nombre = "Deportes" },
            new Genero { Nombre = "Estrategia" }
        );
        context.SaveChanges();
    }

    if (!context.Plataformas.Any())
    {
        context.Plataformas.AddRange(
            new Plataforma { Nombre = "PC" },
            new Plataforma { Nombre = "PlayStation" },
            new Plataforma { Nombre = "Xbox" },
            new Plataforma { Nombre = "Nintendo" }
        );
        context.SaveChanges();
    }
}

app.Run();
