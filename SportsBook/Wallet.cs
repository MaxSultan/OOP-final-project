using System.ComponentModel.DataAnnotations;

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

    // public PlaceBet(BookOdds bookOdds, Validator vaidator, BetSlip slip)
    // {
    //     // is this bet valid?
    //     // subtract amount from bankroll
    //     // add bet to betslip
    // }
}