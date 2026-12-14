using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TournamentOrganizer.Core.Common;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Core.Services;
using TournamentOrganizer.Infrastructure.Data;

public class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSqlServer<TournamentOrganizerDbContext>(
            builder.Configuration.GetConnectionString("DefaultConnection")!.ToString()
        );

        builder.Services.AddScoped<IRepository, Repository>();
        builder.Services.AddScoped<IFollowableService, FollowableService>();
        builder.Services.AddScoped<ISportService, SportService>();

        byte[] key = Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!);

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(options =>
            {
                //!
                options.RequireHttpsMetadata = false;

                options.TokenValidationParameters = new()
                {
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidAudience = builder.Configuration["JWT:Audience"]!,
                    ValidIssuer = builder.Configuration["JWT:Issuer"]!,
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new()
                {
                    OnMessageReceived = context =>
                    {
                        string? token = context.Request.Cookies["token"];
                        if (!string.IsNullOrEmpty(token)) context.Token = token;
                        
                        return Task.CompletedTask;
                    }
                };
            });
        
        builder.Services.AddAuthorization();

        builder.Services.AddControllers();

        var app = builder.Build();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseRouting();
        app.MapControllers();

        app.Run();
    }
}
