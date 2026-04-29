namespace SportsBook;
public class MoneylineSelection : Selection
{
    public Team Team {private set; get;}
    public MoneylineSelection(int odds, Team team) : base(odds)
    {
        Team = team;
    }

    public override string ToString()
    {
        return $"Team: {Team.Abbreviation}, Odds: {base.Odds}";
    }
}