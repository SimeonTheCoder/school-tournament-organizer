using TournamentOrganizer.Core.Common;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Infrastructure.Data;
using TournamentOrganizer.Infrastructure.Data.Models;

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

        var app = builder.Build();

        app.Run();
    }
}
