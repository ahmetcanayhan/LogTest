using LogTest.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Kendi hatamýzý yakalama ara uygulamasý.
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Bütün HTTP isteklerini otomatik loglamak için kullanýlýr.
app.UseSerilogRequestLogging();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
