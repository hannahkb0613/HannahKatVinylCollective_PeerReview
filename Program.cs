// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

using Microsoft.EntityFrameworkCore;
using VinylCollective.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddMemoryCache();
builder.Services.AddSession();
builder.Services.AddDbContext<VinylContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("VinylContext")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();