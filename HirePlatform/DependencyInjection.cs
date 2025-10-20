using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using System.Reflection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Graduate.Infrastructure.Data;
using Graduate.Application.Interfaces.IServices;
using Graduate.Infrastructure.Services;
using Graduate.Infrastructure.Authentication;
using Graduate.Data.Models;
using FluentValidation.AspNetCore;

namespace HirePlatform.Api
{
    public static class DependencyInjection 
    {
        public static IServiceCollection AddDependecies(this IServiceCollection services , IConfiguration configuration )
        {

            //Connection String for calling Data
            var CoonectionString = configuration.GetConnectionString("defaultConnection");
            services.AddDbContext<HireDataContext>(options =>
            options.UseSqlServer(CoonectionString));

            services.AddCors(options =>
            {
                var originsValue = configuration["AllowedOrigins"];

                if (string.IsNullOrWhiteSpace(originsValue))
                {
                    throw new Exception("AllowedOrigins is not configured in appsettings.json.");
                }

                var origins = originsValue
                    .Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                options.AddDefaultPolicy(builder =>
                {
                    builder.WithOrigins(origins)
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials();
                });
            });
            // Add services to the container.
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            //Scoped for Techinican
            services.AddScoped<ITechinicanServices, TechinicanServices>();

            //Scoped for Job
            services.AddScoped<IJobServices, JobServices>();


            //Add Global Mapster
            var mappingConfig = TypeAdapterConfig.GlobalSettings;
            mappingConfig.Scan(Assembly.GetExecutingAssembly());
            services.AddSingleton<IMapper>(new Mapper(mappingConfig));

            //Scoped for IAuthServices
            services.AddScoped<IUserService, UserService>();
            services.AddIdentity<User, IdentityRole>()
                .AddEntityFrameworkStores<HireDataContext>();

            //That's for Fluent Validation
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddFluentValidationAutoValidation();
            
            //Login And Register
            services.AddSingleton<IJwtProvider, JwtProvider>();

            //for JwtOptions
            services.AddOptions<JwtOptions>()
          .BindConfiguration(JwtOptions.SectionName)
          .ValidateDataAnnotations()
          .ValidateOnStart();
            var jwtSettings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();

            //Services for Adding Authentication
            services.AddAuthentication(
                options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.Key!)),
                        ValidIssuer = jwtSettings?.Issuer,
                        ValidAudience = jwtSettings?.Audience,
                    };
                });


            //Add Validation for Email
            services.AddScoped<IEmailServices, EmailService>();

            //Add File Service
            //services.AddScoped<IFileService, FileService>();

            //Add Review Service
            services.AddScoped<IReviewService, ReviewServices>();
            return services;
        }
    }
}
