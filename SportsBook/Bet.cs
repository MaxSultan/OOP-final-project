namespace SportsBook;
public class Bet : IDisposable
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
    decimal Payout => Odds > 0 ? Stake * (Odds / 100m) + Stake : Stake * (100m / Math.Abs(Odds)) + Stake;
    public bool? Win { private set; get; }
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
        game.GameCompleted += OnGamePlayed;
    }

    public event Action<decimal>? BetSettled;
  
    public override string ToString()
    {
        string header = Market == Market.Total ? $"{Event.HomeTeam.Abbreviation} vs {Event.AwayTeam.Abbreviation}\nYour Pick: {((TotalSelection)Selection).Side.ToString()}": $"{Event.HomeTeam.Abbreviation} vs {Event.AwayTeam.Abbreviation}\nYour Pick:{((MoneylineSelection)Selection).Team.Abbreviation}";
        string line = Line != null ? $"Line: {Line}\n": Selection.GetType() == typeof(SpreadSelection) ? $"Line: {((SpreadSelection)Selection).Line}\n" : "";
        string eventComplete = Win == null ? "Projected " : "";
        string payout = Win switch {
            true => $"\u001b[32m{Payout:F2}\u001b[0m",
            false => $"\u001b[31m-{Payout:F2}\u001b[0m",
            _ => $"{Payout:F2}"
        };
        return $"{header}\n{line}Market: {Market.ToString()}\nBet: ${Stake}\nOdds: ({Odds})\n{eventComplete}Payout: ${payout}";
    }

    public void Dispose(){
        Event.GameCompleted -= OnGamePlayed;
    }
    public void OnGamePlayed(Dictionary<string, int> boxScore){
        switch (Market) {
            case Market.Total:
                HandleTotalResolution(boxScore.Values.Aggregate((acc, val) => acc + val));
                break;
            case Market.Moneyline:
                HandleMoneylineResolution(boxScore);
                break;
            case Market.Spread:
                HandleSpreadResolution(boxScore);
                break;
            default:
                return;

        }
    }
    private void HandleTotalResolution(int total){
        bool win = ((TotalSelection)Selection).Side == TotalSelectionSideType.Under ? total < Line : total > Line;
        if(win) {
            Console.WriteLine($"Total bet hit! Payout: {Payout:C}");
            BetSettled?.Invoke(Payout);
            Win = true;
        } else {
            Win = false;
        }
    }
    private void HandleMoneylineResolution(Dictionary<string, int> boxScore){
        string winner = "";
        int winningScore = 0;
       foreach (var (key, value) in boxScore)
        {
            if(value > winningScore){
                winningScore = value;
                winner = key;
            }
        }
        // comparing strings isnt a great solution
        bool win = ((MoneylineSelection)Selection).Team.Abbreviation == winner;
        if(win) {
            Console.WriteLine($"Moneyline bet hit! Payout: {Payout:C}");
            BetSettled?.Invoke(Payout);
            Win = true;
        } else {
            Win = false;
        }
    }
    private void HandleSpreadResolution(Dictionary<string, int> boxScore){
        string winner = "";
        int winningScore = 0;
        int losingScore = 0;
        foreach (var (key, value) in boxScore)
            {
                if(value > winningScore){
                    winningScore = value;
                    winner = key;
                } else {
                    losingScore = value;
                }
            }
        decimal actualSpread = winningScore - losingScore;
        // comparing strings isnt a great solution
        bool win = ((SpreadSelection)Selection).Line > 0 ? (((SpreadSelection)Selection).Team.Abbreviation == winner) && actualSpread > ((SpreadSelection)Selection).Line : actualSpread > ((SpreadSelection)Selection).Line;
        if(win) {
            Console.WriteLine($"Spread bet hit! Payout: {Payout:C}");
            BetSettled?.Invoke(Payout);
            Win = true;
        } else {
            Win = false;
        }
    }
}

public enum BetStatus {Pending, Won, Lost}