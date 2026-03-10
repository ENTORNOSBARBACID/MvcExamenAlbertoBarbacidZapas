using Microsoft.EntityFrameworkCore;
using MvcExamenAlbertoBarbacid.Data;
using MvcExamenAlbertoBarbacid.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<RepositoryZapatillas>();
string connectionString = builder.Configuration.GetConnectionString("SqlZapatillas");
builder.Services.AddDbContext<ZapatillasContext>(options => options.UseSqlServer(connectionString));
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
