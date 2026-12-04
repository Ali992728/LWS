using LWS.Data;
using LWS.IService;
using LWS.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


//setting admin creds
var hasher = new PasswordHasher<string>();

builder.Configuration["Admin:Email"] = "abrar9927@gmail.com";
builder.Configuration["Admin:Password"] =hasher.HashPassword("Admin", "56&,WR5PQyzM");





builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("MonsterASPConnection")));


builder.Services.AddAuthentication(options=>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme=JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options=>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;

    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration.GetValue<string>("Jwt:Issuer"),
        ValidAudience = builder.Configuration.GetValue<string>("Jwt:Audience"),
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("JWT:Key")))
    };
});

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILaptopService, LaptopService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLWSFrontend", policy =>
    {
        policy.WithOrigins("https://lws-ui.onrender.com")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


var app = builder.Build();


// Configure the HTTP request pipeline.


app.UseHttpsRedirection();

app.UseCors("AllowLWSFrontend");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
