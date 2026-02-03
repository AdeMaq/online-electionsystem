//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllersWithViews();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.Run();




using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.DataAccess;
using OnlineElectionSystem.DataAccess.Repositories;
using OnlineElectionSystem.EventManagement;
using OnlineElectionSystem.EventManagement.Interfaces;
using OnlineElectionSystem.EventManagement.EventHandlers;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Add support for static files (HTML, CSS, JS, etc.)
builder.Services.AddDirectoryBrowser();  // Optional: to allow directory browsing for static files
builder.Services.AddSession();
builder.Services.AddTransient<IEventManager, EventManager>();

builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IVoteRepository, VoteRepository>();
builder.Services.AddTransient<IElectionRepository, ElectionRepository>();
builder.Services.AddTransient<ICandidateRepository, CandidateRepository>(); 

builder.Services.AddTransient<IUserEventHandler, UserEventHandler>();
builder.Services.AddTransient<ICandidateEventHandler, CandidateEventHandler>();
builder.Services.AddTransient<IAdminEventHandler, AdminEventHandler>();
builder.Services.AddTransient<IElectionEventHandler, ElectionEventHandler>();
builder.Services.AddTransient<IVoteEventHandler, VoteEventHandler>();

builder.Services.AddRazorPages();
var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=User}/{action=Login}/{id?}");

app.Run();

//app.MapRazorPages();

//app.MapGet("/", () => Results.Redirect("/html/Vote.html"));

//app.Run();

