using System;
using System.Reflection;
using BhutanStay.Dal;
using BhutanStay.Db.Context;
using BhutanStay.Model;
using BhutanStay.Persister;
using BhutanStay.Security.Security;
using BhutanStay.Utility.ApiDocumentation;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Filters;
using FluentValidation.AspNetCore;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

// Read Configuration from appSettings
var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

// Read the EF core enable value
var isEfCoreEnabled = Convert.ToBoolean(config["AppSettings:IsEfCoreEnabled"] ?? "true");

// Initialize Logger
Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(config).CreateLogger();

Log.Information("Application starting...");

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options => { options.Configure(builder.Configuration.GetSection("Kestrel")); });

// Get the namespace of the assembly
var baseNamespace = Assembly.GetExecutingAssembly().GetName().Name ?? "BhutanStay.WebApi";

// Required for swagger
IConfiguration configuration = builder.Configuration;
var environment = builder.Environment;

SecurityInfo.ConfigureSecurityInfo(configuration);

// Load balancing configuration
builder.Services.Configure<ForwardedHeadersOptions>(options => { options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto; });

builder.Services.AddDistributedMemoryCache();

builder.Services.AddScoped<Token, Token>();
builder.Services.AddHttpClient();
builder.Services.AddControllers(option =>
{
    option.Filters.Add(typeof(TransactionFilter));
    option.Filters.Add(typeof(ApiExceptionFilter));
    option.Filters.Add(typeof(LogFilter));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// For FluentValidation
builder.Services.AddMvc()
    .AddFluentValidation(options => { options.RegisterValidatorsFromAssemblyContaining<Program>(); });

// Db Context config
if (isEfCoreEnabled)
{
    builder.Services.AddDbContext<BhutanStayDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("BhutanStayDbConnection") ?? string.Empty, b => b.MigrationsAssembly(baseNamespace)));
    builder.Services.AddScoped<BhutanStayDbContext>();
    builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<BhutanStayDbContext>().AddDefaultTokenProviders();
}
else
{
    builder.Services.AddDbContext<IdentityDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("BhutanStayDbConnection") ?? string.Empty, b => b.MigrationsAssembly(baseNamespace)));
    builder.Services.AddScoped<IdentityDbContext>();
    builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<IdentityDbContext>().AddDefaultTokenProviders();
}

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 9;
    options.Password.RequiredUniqueChars = 1;
});

// Localization and globalization with fluentValidation
builder.Services.ConfigureJwtService();
builder.Services.ConfigureSwaggerService(baseNamespace, "v0", configuration["AppSettings:AppPath"]);

// Dal
builder.Services.AddBhutanStayDal();

// Models
builder.Services.AddBhutanStayModel();

// Community Health Persister & Controllers
builder.Services.AddBhutanStayBusinessPersister();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

builder.Services.AddHealthChecks();

// Configure serilog
builder.Host.UseSerilog();

var app = builder.Build();

// Load balancing
app.UseForwardedHeaders();

if (environment.IsDevelopment())
    app.UseDeveloperExceptionPage();

app.UseRouting();

// Authorization
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = _ => true,
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.ConfigureSwagger(baseNamespace, "v0");

app.Run();