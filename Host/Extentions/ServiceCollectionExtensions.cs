using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Application.Mapping;
using Application.Service;
using Application.Service.Send;
using Host.Hubs;
using Infrastructure.Services.CurrentUser;
using Infrastructures.Persistence.Context;
using Infrastructures.Persistence.Repositories;
using Infrastructures.Persistence.UnitOfWork;
using Infrastructures.Service.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading.RateLimiting;
namespace Host.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDbConnection(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddDbContext<BankNestContext>(opt => opt.UseNpgsql(configuration.GetConnectionString("DevString")));
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<INotificationRecipientRepository, NotificationRecipientRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IBankRepository, BankRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<IAccountTypeRepository, AccountTypeRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IAccountOfficerRepository, AccountOfficerRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();  
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IComplaintRepository, ComplaintRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ILoanRepaymentRepository, LoanRepaymentRepository>();
            services.AddScoped<ILoanRepository, LoanRepository>();
            services.AddScoped<IComplaintChatMessageRepository, ComplaintChatMessageRepository>();
             




            return services;
        }
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<INotificationRecipientService, NotificationRecipientService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IBankService, BankService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IAccountTypeService, AccountTypeService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IAccountOfficerService, AccountOfficerService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IComplaintService, ComplaintService>();
            services.AddHostedService<LoanPenaltyService>();
            
          
            services.AddScoped<IAuthService, AuthService>();
            services.AddTransient<SendMessage, SendMessage>();
            services.AddScoped<ILoanService, LoanService>();
            services.AddScoped<ILoanNotificationService, LoanNotificationService>();
            //services.AddScoped<ICurrentUser, GetCurrentUser>();
            services.AddScoped<IComplaintChatService, ComplaintChatService>();


            return services;
        }
        public static IServiceCollection AddOtherFeatures(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(typeof(LoanMappingProfile));
            services.AddMemoryCache();
            services.AddSignalR();
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]!))

                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // Look for token in the query string for SignalR
                        var accessToken = context.Request.Query["access_token"];

                        // If request is for the hub, extract it
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) &&
                            path.StartsWithSegments("/hubs/ComplaintChat"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                }; options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // Look for token in the query string for SignalR
                        var accessToken = context.Request.Query["access_token"];

                        // If request is for the hub, extract it
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) &&
                            path.StartsWithSegments("/hubs/ComplaintChat"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            }
        );


            services.AddApiVersioning(config =>
            {
                config.DefaultApiVersion = new ApiVersion(1, 0);
                config.AssumeDefaultVersionWhenUnspecified = true;
                config.ReportApiVersions = true;
                config.ApiVersionReader = new UrlSegmentApiVersionReader();  
            });


        
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy => policy.WithOrigins("http://127.0.0.1:5500")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials());
            });

             

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Bank Nest API",
                    Version = "v1",
                    Description = "API documentation for the Bank Flow App"
                });
                 
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid JWT token with Bearer prefix",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                        },
                            Array.Empty<string>()
                    }
                });
            });

            services.AddRateLimiter(options =>
            {
                
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter("global", _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 200,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 1
                    }));

                
                options.AddFixedWindowLimiter("Fixed", opt =>
                {
                    opt.Window = TimeSpan.FromSeconds(30);
                    opt.PermitLimit = 200;
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    opt.QueueLimit = 0;
                });

                options.OnRejected = async (context, token) =>
                {
                    var httpContext = context.HttpContext;

                     
                    TimeSpan retryAfter = TimeSpan.FromMinutes(1); 
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var metadataRetryAfter))
                    {
                        retryAfter = metadataRetryAfter;
                    }

                    httpContext.Response.StatusCode = 429;
                    httpContext.Response.Headers["Retry-After"] = ((int)retryAfter.TotalSeconds).ToString();

                    await httpContext.Response.WriteAsync("Rate limit exceeded. Try again later.");
                };
            });


            services.AddAuthorization(opt =>
            {
                opt.AddPolicy("RequireAdmin",policy =>
                policy.RequireRole("Admin"));
            });


                return services;
        }

    }
}
 