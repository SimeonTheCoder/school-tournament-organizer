using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using TournamentOrganizer.Core.Auth;
using TournamentOrganizer.Core.Common;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Core.Services;
using TournamentOrganizer.Infrastructure;
using TournamentOrganizer.Infrastructure.Data;
using TournamentOrganizer.Infrastructure.Data.Models;
using TournamentOrganizer.Seeding;

public class Program
{
    static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSqlServer<TournamentOrganizerDbContext>(
            builder.Configuration.GetConnectionString("DefaultConnection")!.ToString()
        );

        builder.Services.AddIdentity<User, UserRole>().AddEntityFrameworkStores<TournamentOrganizerDbContext>();

        builder.Services.AddScoped<IRepository, Repository>();
        builder.Services.AddScoped<IFollowableService, FollowableService>();
        builder.Services.AddScoped<ISportService, SportService>();
        builder.Services.AddScoped<ITournamentService, TournamentService>();
        builder.Services.AddScoped<ITeamService, TeamService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<ITokenGenerator, TokenGenerator>();
        builder.Services.AddScoped<IAuthService, AuthService>();

        if(
            builder.Configuration["JWT:Key"] == null ||
            builder.Configuration["JWT:Audience"] == null ||
            builder.Configuration["JWT:Issuer"] == null
        )
        {
            Console.WriteLine("Missing JWT configuration in appsettings!");
        }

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

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        builder.Services.AddControllers();

        var app = builder.Build();

        using (IServiceScope scope = app.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<UserRole>>();

            var dbContext = scope.ServiceProvider.GetRequiredService<TournamentOrganizerDbContext>();

            await UserSeeder.SeedUsersRoles(userManager, roleManager, dbContext);
        }

        app.UseRouting();

        app.UseCors();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
