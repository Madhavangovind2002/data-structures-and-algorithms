using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.MicrosoftAccount;

var builder = WebApplication.CreateBuilder(args);

// Configure Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "Cookies";              // Store login session in cookies
    options.DefaultChallengeScheme = "Google";      // Default provider
})
.AddCookie("Cookies")                               // Cookie authentication
.AddFacebook("Facebook", options =>
{
    options.AppId = builder.Configuration["Authentication:Facebook:AppId"];
    options.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
})
.AddGoogle("Google", options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
})
.AddMicrosoftAccount("Microsoft", options =>
{
    options.ClientId = builder.Configuration["Authentication:Microsoft:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Microsoft:ClientSecret"];
});
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();
builder.Services.AddControllers();

var app = builder.Build();

// Middleware
app.UseStaticFiles();       // Serve wwwroot files (HTML, CSS, JS, etc.)
app.UseAuthentication();    // Enables login
app.UseAuthorization();     // Enables role/claim checks
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

// Home page route
app.MapGet("/", async context =>
{
    if (context.User.Identity?.IsAuthenticated ?? false)
    {
        var name = context.User.Identity.Name ?? "User";
        await context.Response.WriteAsync($"<h2>Hello {name}</h2><br/><a href=\"/logout\">Logout</a>");
    }
    else
    {
        context.Response.Redirect("/index.html"); // Show login page from wwwroot
    }
});

// Login route for providers
//app.MapGet("/login/{provider}", async (string provider, HttpContext context) =>
//{
//    var scheme = char.ToUpper(provider[0]) + provider.Substring(1); // facebook ? Facebook
//    await context.ChallengeAsync(scheme, new AuthenticationProperties { RedirectUri = "/" });
//});


// Logout route
app.MapGet("/logout", async context =>
{
    await context.SignOutAsync("Cookies");
    context.Response.Redirect("/");
});

app.Run();
