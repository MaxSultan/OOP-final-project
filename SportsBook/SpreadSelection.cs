namespace SportsBook;
public class SpreadSelection : MoneylineSelection
{
    public decimal Line {private set; get; }
    public SpreadSelection(int odds, Team team, decimal line) : base(odds, team)
    {
        Line = line;
    }

    public override string ToString()
    {
        return $"Team: {Team.Abbreviation}, Odds: {base.Odds}, Line: {Line}";
    }
}