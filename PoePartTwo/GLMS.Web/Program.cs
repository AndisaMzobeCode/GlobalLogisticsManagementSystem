using GLMS.Web.Services;
using Firebase.Auth;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

// ---------------------------------------------------------------
// API HttpClient
// ---------------------------------------------------------------
builder.Services.AddHttpClient<ApiService>(client =>
{
    var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5110/";
    client.BaseAddress = new Uri(apiBaseUrl);
});

// File Upload
builder.Services.AddScoped<FileService>();

// Strategy Pattern
builder.Services.AddHttpClient<ICurrencyStrategy, LiveCurrencyStrategy>();
builder.Services.AddScoped<CurrencyService>();

// Factory Pattern
builder.Services.AddScoped<IContractFactory, ContractFactory>();

// Observer Pattern
builder.Services.AddScoped<ContractValidationService>();
builder.Services.AddScoped<IContractObserver, ContractObserver>();
builder.Services.AddScoped<ContractSubject>();

builder.Services.AddSession();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();

namespace GLMS.Web
{
    public partial class Program { }
}