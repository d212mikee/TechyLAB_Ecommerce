using static System.Runtime.InteropServices.JavaScript.JSType;
using LogicLayer;
using DataAccess;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

//builder.Services.AddSingleton<IstoreManagement>(sp =>
//{
//    var configuration = sp.GetRequiredService<IConfiguration>();
//    string connectionString = configuration.GetConnectionString("DefaultConnection");
//    return new StoreData(connectionString);
//});
//builder.Services.AddSingleton<StoreManagement>();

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
