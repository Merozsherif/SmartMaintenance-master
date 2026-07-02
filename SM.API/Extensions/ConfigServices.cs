using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SM.API.Shared;
using SM.Application.Validators.Auth;
using SM.Application.Validators.Customers;
using SM.Application.Validators.Requests;
using SM.Core.Entities;
using SM.Infra.Data;
using SM.Infra.Settings;

namespace SM.API.Extensions;

public static class ConfigServices
{
      public static void AddSwaggerGenWithJWtAuth(this IServiceCollection srvs)
      {
            srvs.AddSwaggerGen(opts =>
            {
                  opts.SwaggerDoc("v1", new OpenApiInfo
                  {
                        Version = "v1",
                        Title = "Smart Maintenance Web Api",
                        Contact = new OpenApiContact
                        {
                              Name = "Marim Mohamed",
                              Email = "marimeltaweel26@gmail.com"
                        }
                  });
                  var bearerScheme = new OpenApiSecurityScheme
                  {
                        Type = SecuritySchemeType.Http,
                        Scheme = Constants.SecurityDefinitionScheme,
                        BearerFormat = Constants.SecuritySchemeBearerFormat,
                        In = ParameterLocation.Header,
                        Description = Constants.SecuritySchemeDescription,
                        Name = Constants.SecuritySchemeName,
                  };
                  opts.AddSecurityDefinition(Constants.SecurityDefinitionName, bearerScheme);

                  opts.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
                       {
                           {
                               new OpenApiSecuritySchemeReference(Constants.SecurityDefinitionName, doc),
                               new List<string>()
                           }
                       });
            });

      }

      public static void AddDatabaseConnection(this IServiceCollection services, WebApplicationBuilder builder)
      {
            var connectionStr = builder.Configuration.GetConnectionString("DatabaseString");
            services.AddDbContext<DatabaseContext>(opt => opt.UseNpgsql(connectionStr));
      }

      public static IServiceCollection AddIdentity(this IServiceCollection services)
      {
            services.AddIdentity<User, IdentityRole<int>>().AddEntityFrameworkStores<DatabaseContext>().AddDefaultTokenProviders();
            return services;
      }

      public static void AddJwtConfigurations(this IServiceCollection services, WebApplicationBuilder builder)
      {
            var jwtStr = builder.Configuration.GetSection("JwtSettings");
            services.Configure<JwtSettings>(jwtStr);
            builder.Services.AddScoped(sp => sp.GetRequiredService<IOptions<JwtSettings>>().Value);
            var jwtSettings = jwtStr.Get<JwtSettings>();
            byte[] key = jwtSettings != null ? Encoding.ASCII.GetBytes(jwtSettings.Secret) : [];
            services.AddAuthentication(opt =>
            {
                  opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                  opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                  opt.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(opt =>
            {
                  opt.SaveToken = true;
                  opt.RequireHttpsMetadata = false;
                  opt.TokenValidationParameters = new TokenValidationParameters
                  {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings?.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtSettings?.Audience,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                  };
            });
      }

      public static void AddFluentValidatore(this IServiceCollection services)
      {
            services.AddFluentValidationAutoValidation(config =>
            {
                  config.DisableDataAnnotationsValidation = true;
            });
            services.AddFluentValidationClientsideAdapters();
            services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
            services.AddValidatorsFromAssemblyContaining<CustomerFilterRequestValidator>();
            services.AddValidatorsFromAssemblyContaining<MaintenanceReqRequestValidator>();
      }

}
