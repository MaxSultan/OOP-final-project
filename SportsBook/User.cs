using System.ComponentModel.Design;

namespace SportsBook;
public class User
{
    public Wallet Wallet {private set; get;}
    string FirstName;
    string LastName;
    public BetSlip BetSlip {private set; get;}

    public User(Wallet wallet, string firstName, string lastName, BetSlip betslip)
    {
        Wallet = wallet;
        FirstName = firstName;
        LastName = lastName;
        BetSlip = betslip;
    }
    public void ShowProfile()
    {
        Console.Clear();
        Console.WriteLine($"Welcome {FirstName} {LastName}\nCurrent balance: {Wallet.Bankroll.ToString("C")}\nActive Bets: {(from b in BetSlip.Bets where b.Win == null select b).Count()}");
    }
    public void MakeDeposit()
    {
        decimal amount = InputValidator.GetTypedInput<decimal>("What amount would you like to deposit? ");
        if(amount < 0)
            Console.WriteLine("Sorry the amount must be positive");
        else 
            Wallet.MakeDeposit(amount);
    }
    public void CreateBet(BookOdds selectedBet, decimal stake, Selection selection){
        Wallet.PlaceBet(stake);
        Bet newBet = new Bet(
                game: selectedBet.Event, 
                market: selectedBet.Market,
                selection: selection,
                stake: stake,
                odds: selection.Odds,
                bookOdds: selectedBet,
                line: selectedBet.Line
            );
        Wallet.AddBetListner(newBet);
        BetSlip.AddBet(newBet);
    }
    public void ShowBetHistory(){
        Console.Clear();
        if(BetSlip.Bets.Count() == 0){
            Console.WriteLine("No bet history");
        }
        foreach(var bet in BetSlip.Bets){
            Console.WriteLine("---------------------------");
            Console.WriteLine(bet);
        }
    }
}