using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WeaponAPI.Models;
using WeaponAPI.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("https://weaponapi-bwbtfzfaebe9epg7.swedencentral-01.azurewebsites.net", "http://127.0.0.1:5500");
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });

    options.AddPolicy("AdminFrontend", policy =>
        policy.WithOrigins("https://weaponapi-bwbtfzfaebe9epg7.swedencentral-01.azurewebsites.net", "http://127.0.0.1:5500")
              .WithMethods("POST", "PUT", "DELETE")
              .AllowAnyHeader());
});

builder.Services.AddSingleton<WeaponsRepository>(_ =>
{
    var repo = new WeaponsRepository();
    repo.Add(new Weapon("Excalibur", 100, 2));
    repo.Add(new Weapon("Longbow", 45, 150));
    repo.Add(new Weapon("Dagger", 20, 1));
    repo.Add(new Weapon("Crossbow", 60, 100));
    repo.Add(new Weapon("Warhammer", 85, 3));
    return repo;
});
builder.Services.AddSingleton<UserRepository>(_ =>
{
    var repo = new UserRepository();
    repo.Add(new User { Username = "admin", Password = "admin", Role = Role.Admin });
    repo.Add(new User { Username = "user", Password = "user", Role = Role.User });
    return repo;
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
