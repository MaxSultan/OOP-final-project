public class User
{
    public Wallet Wallet {private set; get;}
    string FirstName;
    string LastName;

    public User(Wallet wallet, string firstName, string lastName)
    {
        Wallet = wallet;
        FirstName = firstName;
        LastName = lastName;
    }

    public void ShowProfile()
    {
        Console.WriteLine(@$"
            Welcome {FirstName} {LastName}
            Current balance: ${Wallet.Bankroll}
            Active Bets: 0
        ");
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
}