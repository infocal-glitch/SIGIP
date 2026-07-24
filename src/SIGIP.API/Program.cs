using System.Reflection;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MediatR;
using SIGIP.Application.Common.Behaviors;
using SIGIP.Domain.Interfaces;
using SIGIP.Infrastructure.Identity;
using SIGIP.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ===== Base de datos (PostgreSQL) =====
builder.Services.AddDbContext<SIGIPDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== Identity =====
builder.Services
    .AddIdentity<SIGIP.Infrastructure.Identity.SigipUser, IdentityRole<Guid>>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<SIGIPDbContext>()
    .AddDefaultTokenProviders();

// ===== JWT =====
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// ===== CQRS / MediatR / AutoMapper / FluentValidation =====
var applicationAssembly = Assembly.Load("SIGIP.Application");
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));
builder.Services.AddAutoMapper(applicationAssembly);
builder.Services.AddValidatorsFromAssembly(applicationAssembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// ===== Repositorios =====
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<SIGIP.Application.Common.Interfaces.IReporteInventarioService, SIGIP.Infrastructure.Reportes.ReporteInventarioService>();
builder.Services.AddScoped<SIGIP.Application.Common.Interfaces.IPanelIAService, SIGIP.Infrastructure.IA.PanelIAService>();
builder.Services.AddHttpClient<SIGIP.Infrastructure.IA.PanelIAService>();
builder.Services.AddScoped<SIGIP.Application.Common.Interfaces.IBackupService, SIGIP.Infrastructure.Backups.PostgresBackupService>();

// ===== SignalR (notificaciones en tiempo real) =====
builder.Services.AddSignalR();

// ===== CORS (Blazor Web App consumiendo la API) =====
builder.Services.AddCors(options =>
{
    var origenesConfigurados = builder.Configuration["AllowedOrigins"];
    options.AddPolicy("SigipWebPolicy", policy =>
    {
        if (string.IsNullOrWhiteSpace(origenesConfigurados) || origenesConfigurados == "*")
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
        else
        {
            policy.WithOrigins(origenesConfigurados.Split(','))
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
    });
});

// ===== Controllers + Swagger =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "SIGIP API", Version = "v1", Description = "Sistema Integral de Gestión de Inventario Patrimonial" });
    c.AddSecurityDefinition("Bearer", new()
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header
    });
    c.AddSecurityRequirement(new()
    {
        { new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SIGIPDbContext>();
    await dbContext.Database.EnsureCreatedAsync(); // crea las tablas si no existen todavia
    await SIGIP.Infrastructure.Identity.IdentitySeeder.SembrarAsync(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // sirve wwwroot/uploads/bienes/* (fotografías)
app.UseCors("SigipWebPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
