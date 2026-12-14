namespace TournamentOrganizer.Infrastructure.Data.Constants;

public static class SizeConstants
{
    public static class SportConstants
    {
        public const int SportNameMaxLength = 50;
        public const int SportNameMinLength = 2;   
    }

    public static class TeamConstants
    {
        public const int TeamNameMaxLength = 100;
        public const int TeamNameMinLength = 2;   
    }

    public static class TournamentConstants
    {
        public const int TournamentNameMaxLength = 200;
        public const int TournamentNameMinLength = 2;
    }

    public static class RoundConstants
    {
        public const int RoundResultMaxLength = 100;
    }

    public static class UserConstants
    {
        public const int MaxNameLength = 50;
    }
}