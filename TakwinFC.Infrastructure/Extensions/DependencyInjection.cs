using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using System.Text;
using Takwin.Data.DBEntities.Identity;
using Takwin.Infrastructure.Data;
using TakwinFC.Infrastructure.Filters;

namespace TakwinFC.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        // ===============================
        // Identity Configuration
        // ===============================
        public static IServiceCollection ConfigureIdentity(
            this IServiceCollection services)
        {
            services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 8;

                // User settings (Arabic usernames supported)
                options.User.RequireUniqueEmail = false;
                options.User.AllowedUserNameCharacters =
                    "اأإبتثجحخدذرزسشصضطظعغفقكلمنهوي" +
                    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+ " +
                    "\u0600-\u06FF";

                // Sign-in settings
                options.SignIn.RequireConfirmedEmail = false;

                // Lockout settings
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<TakwinFCDbContext>()
            .AddDefaultTokenProviders();

            return services;
        }

        public static void ConfigureIdentityOptions(this IServiceCollection services)
        {

            services.Configure<IdentityOptions>(options =>
            {
                options.User.RequireUniqueEmail = false;
                options.SignIn.RequireConfirmedEmail = false;
                options.User.AllowedUserNameCharacters =
                    "اأإبتثجحخدذرزسشصضطظعغفقكلمنهويabcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+ " +
                    "\u0600-\u06FF" + null + ""; // Arabic Unicode range
            });
        }
        public static void ConfigureCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                {
                    builder.WithOrigins(
                            "http://localhost:8080",
                            "http://localhost:5050",
                            "http://localhost:5055",
                            "https://ajyaleacademy.com",
                            "https://admin.ajyaleacademy.com",
                            "https://ajyal-academy-admin.vercel.app",
                            "https://ajyal-academy-six.vercel.app")
                           .AllowAnyHeader()
                           .AllowAnyMethod()
                           .AllowCredentials()
                           .WithExposedHeaders("X-Pagination");
                });
            });
        }
        public static void ConfigureJWT(this IServiceCollection services, IConfiguration configuration)
        {
            var secretKey = configuration["JwtSettings:TokenKey"];

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) &&
                            (path.StartsWithSegments("/chatHub") || path.StartsWithSegments("/trackingHub")))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        }



        public static void ConfigureSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "TakwinFC API for mobile & web applications",
                    Description = "TakwinFC API built with ASP.NET Core to manage football academies, teams, players, training sessions, matches, and communicate seamlessly with mobile and web applications.",
                    Contact = new OpenApiContact
                    {
                        Name = "Mahmoud Sameer",
                        Email = "mahmoudsameer059@gmail.com"
                    },
                    Version = "v1"
                });
                options.UseInlineDefinitionsForEnums();


                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Place to add JWT with Bearer",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"

                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                            Name = "Bearer",
                        },
                        new List<string>()
                    }
                });



                options.OperationFilter<AcceptLanguageHeaderFilter>();
            });
        }

        public static void ConfigureEmailSender(this IServiceCollection services)
        {
            services.AddTransient<IEmailService, EmailService>();
        }

    }
}
