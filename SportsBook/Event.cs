namespace SportsBook;
public class Event
{
    public Team HomeTeam {get; private set;}
    public Team AwayTeam {get; private set;}
    public DateTime GameDate {get; private set;}
    int Season;
    public int ID {get; private set;}

    public bool Settled {get; private set;}
    public int? HomeTeamScore {get; private set;}
    public int? AwayTeamScore {get; private set;}
    public event Action<Dictionary<string, int>>? GameCompleted;

    public Event(Team homeTeam, Team awayTeam, DateTime gameDate, int season, int id)
    {
        HomeTeam = homeTeam;
        AwayTeam = awayTeam;
        GameDate = gameDate;
        Season = season;
        ID = id;
        Settled = false;
    }

    public void GamePlayed()
    {
        Random rand = new Random();
        AwayTeamScore = rand.Next(52);
        HomeTeamScore = rand.Next(52);
        
        Dictionary<string, int>boxScore = new Dictionary<string, int>{ 
            {HomeTeam.Abbreviation, HomeTeamScore ?? 0}, 
            {AwayTeam.Abbreviation, AwayTeamScore ?? 0}
        };
        GameCompleted?.Invoke(boxScore);
        Settled = true;
    }

    public override string ToString()
    {
        return $"ID: {ID} - {AwayTeam.Abbreviation} @ {HomeTeam.Abbreviation} on {GameDate}";
    }
}