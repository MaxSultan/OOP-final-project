namespace SportsBook;

public class Wallet
{
    public decimal Bankroll {private set; get;}

    public Wallet(decimal bankroll)
    {
        Bankroll = bankroll;
    }
    public void MakeDeposit(decimal deposit)
    {
        Bankroll += deposit;
    }

    public void PlaceBet(decimal stake)
    {
       Bankroll -= stake;
    }
}