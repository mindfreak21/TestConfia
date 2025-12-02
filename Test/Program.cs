using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Test.Core.Configuration;
using Test.Core.Interfaces;
using Test.Core.Services;
using Test.Infrastructure.Data;
using Test.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

// secret key
var secret = builder.Configuration.GetValue<string>("JwtConfig:Secret");

if (string.IsNullOrEmpty(secret))
{
    // Es buena práctica verificar que la clave exista
    throw new InvalidOperationException("La clave secreta JWT (JwtConfig:Secret) no está configurada.");
}
var key = Encoding.ASCII.GetBytes(secret); // Conviert

// get the conectionstring
var connectionString = builder.Configuration.GetConnectionString("TestConnection");

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApplicationDBContext>(options => options.UseAzureSql(connectionString));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; 
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false, 
        ValidateAudience = false, 
        ValidateLifetime = true 
    };
});
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IncidenciaService>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<NivelService>();
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JwtConfig"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();

app.UseAuthorization();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();

app.Run();
