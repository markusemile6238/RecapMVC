using Microsoft.Data.SqlClient;
using System.Data.Common;
using Ibll = Cinema_BLL.Repository;
using Bll = Cinema_BLL.Services;
using Idal = Cinema_DAL.Repositories;
using Dal = Cinema_DAL.Services;

var builder = WebApplication.CreateBuilder(args);
var environment = builder.Environment;

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();
string? connectionString= "";

if (environment.IsEnvironment("Work")){
    connectionString = builder.Configuration.GetConnectionString("connection.work");
}else if (environment.IsEnvironment("Personal")){
    connectionString = builder.Configuration.GetConnectionString("connection.personal");
}
else
{
    connectionString = builder.Configuration.GetConnectionString("connection.work");
}

builder.Services.AddSession();

    // Add services to the container.
    builder.Services.AddControllersWithViews();

// definit les instances de dependances qui seront distribué dsans les services quoi en ont besoin
builder.Services.AddScoped<DbConnection>(sp => new SqlConnection(connectionString));
builder.Services.AddScoped<Idal.IFilmRepository,Dal.FilmService>();
builder.Services.AddScoped<Ibll.IFilmRepository,Bll.FilmService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
