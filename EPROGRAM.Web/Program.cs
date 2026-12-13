using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Session dependencies

builder.Services.AddDistributedMemoryCache(); // in-memory cache for session

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(120); // session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});




var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".apk"] = "application/vnd.android.package-archive";

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// enable Session BEFORE Authorization
app.UseSession();

// Session out হলে login page-এ পাঠানোর global guard
app.Use(async (context, next) =>
{
    var path = context.Request.Path;
    if (path.StartsWithSegments("/Account")
        || path.StartsWithSegments("/assets")
        || path.StartsWithSegments("/lib")
        || path.StartsWithSegments("/css")
        || path.StartsWithSegments("/js")
        || path.StartsWithSegments("/images")
        || path.StartsWithSegments("/downloads")
        || path.StartsWithSegments("/favicon.ico"))
    {
        await next();
        return;
    }

    // Session নেই -> AJAX হলে 401, না হলে login page
    var userId = context.Session.GetInt32("UserId");
    if (!userId.HasValue)
    {
        var isAjax = string.Equals(context.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
        if (isAjax)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        context.Response.Redirect("/Account/Login");
        return;
    }

    await next();
});
// Session out guard end

app.UseAuthorization();

// Redirect missing pages to Under Development page
app.Use(async (context, next) =>
{
    await next();

    if (context.Response.HasStarted) return;
    if (context.Response.StatusCode != StatusCodes.Status404NotFound) return;

    var path = context.Request.Path;
    if (path.StartsWithSegments("/Dashboard/UnderDevelopment", StringComparison.OrdinalIgnoreCase)) return;

    var isAjax = string.Equals(context.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
    if (isAjax) return;

    context.Response.Redirect("/Dashboard/UnderDevelopment");
});

// Default route goes to Login page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
