using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Text;
using Takwin.Data.DBEntities.Identity;
using Takwin.Infrastructure.Data;
using TakwinFC;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.Data.Seed;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Filters;
using TakwinFC.Infrastructure.Helpers;
using TakwinFC.Infrastructure.Services;
using TakwinFC.UseCases.AuthCases.RegisterUserCommand;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Connect to database
var TakwinFCConnection = builder.Configuration.GetConnectionString("TakwinFCConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<TakwinFCDbContext>(options =>
{
    options.UseSqlServer(TakwinFCConnection);
    options.EnableSensitiveDataLogging();
});

builder.Services.AddScoped<LocalizationService>();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
var supportedCultures = new[] { "en", "ar" };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("ar"),
    SupportedCultures = supportedCultures.Select(c => new CultureInfo(c)).ToList(),
    SupportedUICultures = supportedCultures.Select(c => new CultureInfo(c)).ToList()
};

builder.Services.AddHttpClient();


// Application services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register application services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IEmailTemplateService, EmailTemplateService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IRepositoryManager, RepositoryManager>();

builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR();

builder.Services.AddAuthentication();
builder.Services.ConfigureIdentity();
builder.Services.ConfigureIdentityOptions();
builder.Services.ConfigureJWT(builder.Configuration);
builder.Services.ConfigureCors();
builder.Services.ConfigureEmailSender();
builder.Services.ConfigureSwagger();




builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});


// Add AutoMapper
builder.Services.AddAutoMapper(typeof(TakwinFCProfile).Assembly);

// Add MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(Program).Assembly,                  // Assembly A (where Program.cs is located)
    typeof(RegisterUserCommand).Assembly
// typeof(CreateCategoryCommand).Assembly
));


// Add SignalR
builder.Services.AddSignalR();


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();



var app = builder.Build();
app.UseCors("CorsPolicy");

using (var scope = app.Services.CreateScope())
{
    // Seed roles and super admin
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

app.UseStaticFiles();
app.ConfigureExceptionHandler();
app.UseRequestLocalization(localizationOptions); 

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();
