namespace SportsBook;
public class Event
{
    public Team HomeTeam {get; private set;}
    public Team AwayTeam {get; private set;}
    public DateTime GameDate {get; private set;}
    int Season;
    public int ID {get; private set;}

    public bool Settled {get; private set;}

    public Event(Team homeTeam, Team awayTeam, DateTime gameDate, int season, int id)
    {
        HomeTeam = homeTeam;
        AwayTeam = awayTeam;
        GameDate = gameDate;
        Season = season;
        ID = id;
        Settled = false;
    }
}