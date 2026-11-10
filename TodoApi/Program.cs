using Microsoft.EntityFrameworkCore;
using TodoApi.Models;
using MySQL;
using Service;
using Microsoft.AspNetCore.Authentication.Cookies;
//using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//builder.Services.AddDbContext<TodoContext>(opt =>
//    opt.UseInMemoryDatabase("TodoList"));
//String connSTring = Environment.GetEnvironmentVariable("DefaultConnection");
//String connSTring = "server=localhost;port=3306;user=root;password=root;database=fittrack;";
String connSTring = "server=127.0.0.1;uid=root;pwd=root;database=fittrack";
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
.AddCookie(options =>
    {
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        options.SlidingExpiration = true;
        options.AccessDeniedPath = "/Forbidden/";
    });

builder.Services.AddDbContext<GymContext>(options => options.UseSqlServer(connSTring));
var app = builder.Build();
//builder.Services.AddScoped<PasswordService>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
        app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}
//new ones here without extra line break
app.UseAuthentication();
app.MapDefaultControllerRoute();
var cookiePolicyOptions = new CookiePolicyOptions
{
    MinimumSameSitePolicy = SameSiteMode.Strict,
};

app.UseCookiePolicy(cookiePolicyOptions);
//end of added stuff

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
