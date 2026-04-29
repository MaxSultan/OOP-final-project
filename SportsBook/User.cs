namespace SportsBook;
public class User
{
    public Wallet Wallet {private set; get;}
    string FirstName;
    string LastName;
    BetSlip BetSlip;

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
        Console.WriteLine($"Welcome {FirstName} {LastName}\nCurrent balance: {Wallet.Bankroll.ToString("C")}\nActive Bets: {BetSlip.Bets.Count()}");
    }

    public void MakeDeposit()
    {
        Console.WriteLine("\n\n");
        Console.Write("What amount would you like to deposit? ");
        string? rawAmount = Console.ReadLine();
        if(decimal.TryParse(rawAmount, out decimal amount)){
            if(amount < 0)
            {
                Console.WriteLine("Sorry the amount must be positive");
            }
            Wallet.MakeDeposit(amount);
        } else
        {
            Console.WriteLine("Sorry thats not a valid amount. ");
        }
    }

    public void PlaceBet(List<BookOdds> availableBets)
    {
        Console.Clear();
        int betID = InputValidator.GetTypedInput<int>("Enter the ID of the Bet you would like to place: ");
        BookOdds selectedBet = (from availableBet in availableBets where availableBet.ID == betID select availableBet).FirstOrDefault();
        if (selectedBet != null)
        {
            selectedBet.PrintOdds();
            Console.WriteLine($"Your wallet contains {Wallet.Bankroll}");
            decimal stake = InputValidator.GetTypedInput<decimal>("What amount would you like to bet? ");
            if (ValidationService.IsBetValid(wallet: Wallet, game: selectedBet.Event, stake: stake, betId: betID, slip: BetSlip))
            {
                // get users selection
                Console.WriteLine("Make a selection");
                for(int i = 0; i < selectedBet.Selections.Count(); i++){
                    Console.WriteLine($"{i} - {selectedBet.Selections[i].ToString()}");
                }
                int selectionInput = InputValidator.GetTypedInput<int>("");
                if (selectionInput > 1 || selectionInput < 0) {
                    Console.WriteLine("Thats not a valid selection");
                    return;
                }
                Selection selection = selectedBet.Selections[selectionInput];

                // confirmation message?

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
            } else {
                Console.WriteLine("There was an issue placing your bet");
            }
            
        } 
        else
        {
            Console.WriteLine("Please select an available bet");
        }
    }

    public void ShowBetHistory(){
        Console.Clear();
        Console.WriteLine("\n");
        if(BetSlip.Bets.Count() == 0){
            Console.WriteLine("No bet history");
        }
        foreach(var bet in BetSlip.Bets){
            Console.WriteLine("---------------------------");
            Console.WriteLine(bet);
        }
    }
}