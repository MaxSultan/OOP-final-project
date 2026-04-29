namespace SportsBook;
public class Bet
{
    Event Event;
    Market Market;
    Selection Selection;
    decimal Stake;
    // BookOdds can change as the game is played, so we need to save your odds when you place the bet
    int Odds;
    // BookOdds can change as the game is played, so we need to save your line when you place the bet
    decimal? Line;
    public BookOdds BookOdds { private set; get; }
    decimal Payout => Odds > 0 ? Stake * ((decimal)Odds / 100) : Stake * (100m / Math.Abs(Odds));
    public Bet(Event game, Market market, Selection selection, decimal stake, int odds, BookOdds bookOdds, decimal? line)
    {
        Event = game;
        Market = market;
        Selection = selection;
        Stake = stake;
        Odds = odds;
        BookOdds = bookOdds;
        if(line != null)
        {
            Line = line;
        }
    }

  
    public override string ToString()
    {
        string header = Market == Market.Total ? $"{Event.HomeTeam.Abbreviation} vs {Event.AwayTeam.Abbreviation}\nYour Pick: {((TotalSelection)Selection).Side.ToString()}": $"{Event.HomeTeam.Abbreviation} vs {Event.AwayTeam.Abbreviation}\nYour Pick:{((TeamSelection)Selection).Team.Abbreviation}";
        string line = Line != null ? $"Line: {Line}\n": "";
        return $"{header}\n{line}Market: {Market.ToString()}\nBet: ${Stake}\nOdds: ({Odds})\nProjected Payout: ${Payout}";
    }
}

public enum BetStatus {Pending, Won, Lost}