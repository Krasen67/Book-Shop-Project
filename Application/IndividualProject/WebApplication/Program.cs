using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authentication.Cookies;
using LogicLayer.Managers;
using DataAccessLayer.Interfaces;
using DataAccessLayer;

var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = new PathString("/AccessDenied");
        options.AccessDeniedPath = new PathString("/AccessDenied");
    });

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IOTimeout = TimeSpan.FromHours(10);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

});

//Dependency injection
builder.Services.AddScoped<IProductDBManager, ProductDBManager>();  // Register the DBManager implementation
builder.Services.AddScoped<ProductManager>();

builder.Services.AddScoped<ICartDBManager, CartDBManager>();  // Register ICartDBManager with its implementation
builder.Services.AddScoped<Cart>();  // Register Cart

builder.Services.AddScoped<ICredentialServiceDBManager, CredentialServiceDBManager>();  // Register ICredentialServiceDBManager with its implementation
builder.Services.AddScoped<CredentialService>();  // Register CredentialService

builder.Services.AddScoped<IOrderDBManager, OrderDBManager>();  // Register IOrderDBManager with its implementation
builder.Services.AddScoped<OrderManager>();  // Register OrderManager

builder.Services.AddScoped<IUserDBManager, UserDBManager>();  // Register IUserDBManager with its implementation
builder.Services.AddScoped<UserManager>();  // Register UserManager
// Add services to the container.
builder.Services.AddRazorPages();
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
app.UseAuthorization();
app.UseSession();

//Pictures
app.UseStaticFiles();

app.MapRazorPages();

app.Run();
