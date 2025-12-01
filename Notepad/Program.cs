using Microsoft.EntityFrameworkCore;
using Notepad.Context;
using Notepad.Models;
using Notepad.Middleware;
using Notepad.Interface.Repository;
using Notepad.Implementation.Repository;
using Notepad.Interface.Services;
using Notepad.Implementation.Services;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<INoteRepository, NoteRepository>()
    .AddScoped<INoteServices, NoteServices>();

builder.Services.AddDbContext<NoteContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("NoteContext"),
        new MySqlServerVersion(new Version(9, 0, 0))
    ));

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseMiddleware<Notepad.Middleware.DeviceIdMiddleWare>();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Notes}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
