using Application.Interfaces.Service;
using Hangfire;
using Hangfire.PostgreSql;
using Host.Extensions;
using Host.Hubs;
using Infrastructures.Settings;
using Serilog;

internal class Program
{
    //AdeZenith,BasitZenith,AdeCurrentDiamond,BasitCurrentDiamond,AdeOpay,BasitOpay,AdeUBA,BasitUBA,BasitGTB,AdeGTB,AdeFirstBank,BasitFirstBank,BasitAccessBank,AdeAccessBank,Sobrex,9001427046,abdulkabirfagbohun@gmail.com,9081126651
    //Qwerty12#
    private static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration().MinimumLevel.Information().Enrich.WithProperty("App Name", "Bank Nest App").WriteTo.Console().WriteTo.File("logs/logger.txt", rollingInterval: RollingInterval.Day).Enrich.FromLogContext().CreateLogger();
        var builder = WebApplication.CreateBuilder(args);
        
        

        builder.Host.UseSerilog();
        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddOtherFeatures(builder.Configuration);


        builder.Services.AddDbConnection(builder.Configuration);
        
        builder.Services.AddRepositories(builder.Configuration);

        builder.Services.AddServices(builder.Configuration);

        builder.Services.Configure<JWTSettings>(builder.Configuration.GetSection("JWT"));

        builder.Services.Configure<SendInBlueSettings>(builder.Configuration.GetSection("SendInBlue"));

        builder.Logging.AddConsole();

        builder.Logging.ClearProviders();

        builder.Logging.SetMinimumLevel(LogLevel.Information);


        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bank Nest API v1");
            });
        }
        app.UseHttpsRedirection();
        app.UseCors("AllowAll");
        app.UseRateLimiter();

        app.UseAuthentication();

        app.UseAuthorization();
        app.UseStaticFiles();

        app.MapControllers();
        app.MapHub<ComplaintChatHub>("/hubs/ComplaintChat");
        app.MapHub<LoanNotificationHub>("/hubs/loanNotificationHub");

       
        app.Run();
    }
}