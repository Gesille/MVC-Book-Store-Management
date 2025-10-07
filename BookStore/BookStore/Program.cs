using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

//Add configuration and connectionString

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Replace "SqlCon" with the actual key used in your appsettings.json file
var connectionString = configuration.GetConnectionString("SqlCon");

builder.Services.AddDbContext<BookStoreDBContext>(options =>
{
    options.UseSqlServer(connectionString);

});

// end  configuration and connectionString


builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IRepository<Author>, AuthorDbRepository>();
builder.Services.AddScoped<IRepository<Book>, BookDbRepository>();

builder.Services.AddMvc();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseStatusCodePages();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();


app.MapControllerRoute(
  name: "Author",
  pattern: "{controller=Author}/{action=Index}/{id?}");

app.Run();
