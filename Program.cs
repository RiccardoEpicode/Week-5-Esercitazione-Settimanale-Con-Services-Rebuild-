using Library.Context;
using Library.Models.Entities;
using Library.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//REGISTER SERVICES FOR DEPENDECY INJECTION
builder.Services.AddScoped<LogService>(); // IT IS USED TO SEND CONSOLE MESSAGES
builder.Services.AddScoped<BookService>(); // IT IS USED TO ADD THE BOOK SERVICE

// ADD DbContext SERVICE
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer( //CONNECT TO SQL SERVER
        builder.Configuration.GetConnectionString("DefaultConnection") // GETS CONNECTION STRING FROM appsettings.json
        )
    );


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
