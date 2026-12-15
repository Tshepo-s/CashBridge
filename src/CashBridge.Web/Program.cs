using CashBridge.Web.Services;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
var builder=WebApplication.CreateBuilder(args);builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o=>{o.Cookie.Name=".CashBridge.Session";o.Cookie.HttpOnly=true;o.Cookie.IsEssential=true;o.IdleTimeout=TimeSpan.FromHours(8);});
builder.Services.AddHttpClient<CashBridgeApiClient>(c=>{c.BaseAddress=new Uri(builder.Configuration["Api:BaseUrl"]!);c.Timeout=TimeSpan.FromSeconds(30);});
var app=builder.Build();

if (!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Home/Error");app.UseHsts();
}app.UseHttpsRedirection();app.UseStaticFiles();app.UseRouting();app.UseSession();app.MapControllerRoute("default","{controller=Home}/{action=Index}/{id?}");app.Run();
