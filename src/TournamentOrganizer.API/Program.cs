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

        builder.Services.AddControllers();

        var app = builder.Build();

        app.UseRouting();
        app.MapControllers();

        app.Run();
    }
}
