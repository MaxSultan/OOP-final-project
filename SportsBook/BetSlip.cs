namespace SportsBook;
public class BetSlip
{
    public List<Bet> Bets {private set; get; } = [];

    public void AddBet(Bet bet)
    {
        Bets.Add(bet);
    }
}