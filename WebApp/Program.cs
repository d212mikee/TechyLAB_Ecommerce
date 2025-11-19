using static System.Runtime.InteropServices.JavaScript.JSType;
using LogicLayer;
using DataAccess;
using Microsoft.AspNetCore.Authentication.Cookies;
using DataAccess.Respositories;
using DomainLayer.Interfaces;
using DomainLayer;
using LogicLayer.Management;
using LogicLayer.ManagementInterfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Configuration.AddInMemoryCollection(new Dictionary<string, string>
{
    { "ConnectionStrings:DefaultConnection", "Server=mssqlstud.fhict.local;Database=dbi522617_individual;User Id=dbi522617_individual;Password=246810;" },
    { "Logging:LogLevel:Default", "Information" },
    { "Logging:LogLevel:Microsoft", "Warning" },
    { "Logging:LogLevel:Microsoft.Hosting.Lifetime", "Information" }
});

builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

builder.Services.AddSingleton<IStoreData, StoreDAL>();
builder.Services.AddSingleton<IStoreManagement, StoreManagement>();

builder.Services.AddSingleton<IUserData, UserDAL>();
builder.Services.AddSingleton<IUserManagement, UserManagement>();

builder.Services.AddSingleton<IOrderData, OrderDAL>();
builder.Services.AddSingleton<IOrderManagement, OrderManagement>();

builder.Services.AddSingleton<IReviewData, ReviewDAL>();
builder.Services.AddSingleton<IReviewManagement, ReviewManagement>();

builder.Services.AddSingleton<IAlgorithmManagement, AlgorithmManagement>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = new PathString("/Index");
        options.AccessDeniedPath = new PathString("/SignIn");
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

//app.UseSession();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
