namespace SportsBook;

public class Wallet : IDisposable
{
    public decimal Bankroll {private set; get;}
    List<Bet> ActiveBets = [];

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

    public void OnBetSettled(decimal payout)
    {
        Bankroll += payout;
    }

    public void AddBetListner(Bet bet)
    {
        bet.BetSettled += OnBetSettled;
        ActiveBets.Add(bet);
    }

    public void Dispose()
    {
        foreach(var bet in ActiveBets)
            bet.BetSettled -= OnBetSettled;
    }
}