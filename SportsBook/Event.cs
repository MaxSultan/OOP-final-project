public class Event
{
    public Team HomeTeam;
    public Team AwayTeam;
    public DateTime GameDate;
    int Season;
    int ID;

    public Event(Team homeTeam, Team awayTeam, DateTime gameDate, int season, int id)
    {
        HomeTeam = homeTeam;
        AwayTeam = awayTeam;
        GameDate = gameDate;
        Season = season;
        ID = id;
    }
}