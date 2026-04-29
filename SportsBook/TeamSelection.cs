namespace SportsBook;
public class TeamSelection : Selection
{
    public Team Team {private set; get;}
    public TeamSelection(int odds, Team team) : base(odds)
    {
        Team = team;
    }

    public override string ToString()
    {
        return $"Team: {Team.Abbreviation}, Odds: {base.Odds}";
    }
}