using System.Collections.Specialized;
using System.ComponentModel.Design;
using System.IO;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using SportsBook;

static void Main()
{
    Wallet wallet = new Wallet((decimal)1000);
    BetSlip betSlip = new BetSlip();
    User currentUser = new User(wallet, firstName: "Max", lastName: "Sultan", betSlip);
    List<Team> Teams = SportsBookData.LoadTeams();
    List<Event> Events = SportsBookData.LoadEvents(Teams);
    List<BookOdds> BookOdds = SportsBookData.LoadBookOdds(teams: Teams, events: Events);    
    Dictionary<string, Action> signedInOptions = new Dictionary<string, Action>{
            {"View upcoming games/odds", () => DisplayMenu.ShowBets((from bo in BookOdds where bo.Event.Settled == false select bo).Cast<BookOdds>().ToList())}, 
            {"Show My Profile", () => currentUser.ShowProfile()},
            {"Place a bet", () => DisplayMenu.PlaceBet(BookOdds, currentUser)},
            {"Deposit money", () => currentUser.MakeDeposit()},
            {"Trigger game finish event", () => DisplayMenu.ShowGames(Events)},
            {"View betting history and betslip", () => currentUser.ShowBetHistory()}
    };

    DisplayMenu.DisplayGreeting();
    bool KeepGoing = true;
    while (KeepGoing){
        DisplayMenu.ShowMenu(signedInOptions);
        DisplayMenu.GetUserMenuSelection(signedInOptions, ref KeepGoing);
    }
}

Main();

public static class DisplayMenu
{
    public static void DisplayGreeting()
    {
        Console.Clear();
        Console.WriteLine("==============================");
        Console.WriteLine("   Welcome to Sportsbook      ");
        Console.WriteLine("==============================");
    }
    public static void ShowMenu(Dictionary<string, Action> options)
    {
        Console.WriteLine("");
        for (int i = 0; i < options.Count; i++)
        {
            // if there are ordering problems its cause you're indexing into a dictionary
            var entry = options.ElementAt(i);
            Console.WriteLine($"{i} - {entry.Key}");
        }
    }
    public static void ShowBets(List<BookOdds> availableBets){
        Console.Clear();

        for(int i = 0; i < availableBets.Count(); i++)
            Console.WriteLine($"{availableBets[i]}");
    }
    public static void GetUserMenuSelection(Dictionary<string, Action> options, ref bool KeepGoing){
        ConsoleKeyInfo input = Console.ReadKey();
        if(input.Key == ConsoleKey.Escape){
            KeepGoing = false;
            return;
        }
        if (char.IsDigit(input.KeyChar))
        {
            int parsedKey = input.KeyChar - '0';
            if (parsedKey > options.Count || parsedKey < 0) Console.WriteLine("Your input did not match a valid option");    
            else
            {
               options.ElementAt(parsedKey).Value?.Invoke();
            }
        } else Console.WriteLine("There was a problem with your input");
    }
    public static void ShowGames(List<Event> games){
        Console.Clear();
        foreach(var game in from g in games where g.Settled == false select g)
            Console.WriteLine(game);
        int gameSelectionID = InputValidator.GetTypedInput<int>("Select an ID of the game you wish to simulate: ");
        IEnumerable<Event> selectedGame = from game in games where game.ID == gameSelectionID && game.Settled == false select game;
        if(selectedGame.Any()){
            selectedGame.First().GamePlayed();
        } else {
            Console.WriteLine("Not a valid selection");
        }
    }
    public static void PlaceBet(List<BookOdds> availableBets, User user)
    {
        Console.Clear();
        int betID = InputValidator.GetTypedInput<int>("Enter the ID of the Bet you would like to place: ");
        BookOdds selectedBet = (from availableBet in availableBets where availableBet.ID == betID select availableBet).FirstOrDefault();
        if (selectedBet != null)
        {
            Console.WriteLine(selectedBet);
            Console.WriteLine($"Your wallet contains {user.Wallet.Bankroll:C}");
            decimal stake = InputValidator.GetTypedInput<decimal>("What amount would you like to bet? ");
            if (ValidationService.IsBetValid(wallet: user.Wallet, game: selectedBet.Event, stake: stake, betId: betID, slip: user.BetSlip))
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
                user.CreateBet(selectedBet: selectedBet, stake: stake, selection: selection);
            } else {
                Console.WriteLine("There was an issue placing your bet");
            }
            
        } 
        else
        {
            Console.WriteLine("Please select an available bet");
        }
    }
}

public static class SportsBookData
{
    public static List<Team> LoadTeams()
    {
        string TeamsDataPath = "./data/Team.json";
        // load Teams JSON
        string json = File.Exists(TeamsDataPath) ? File.ReadAllText(TeamsDataPath) : "[]";
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters =
            {
                new JsonStringEnumConverter()
            }
        };

        var Teams = JsonSerializer.Deserialize<List<Team>>(json, options);
        return Teams;
    }
    public static List<Event> LoadEvents(List<Team> teams)
    {
        string EventsDataPath = "./data/Events.json";
        string JsonEvents = File.Exists(EventsDataPath) ? File.ReadAllText(EventsDataPath) : "[]";
        List<Event> Events = [];
        JsonArray events = (JsonArray)JsonNode.Parse(JsonEvents);

        foreach(var e in events)
            Events.Add(
                new Event(
                    id: (int)e["id"], 
                    homeTeam: (from team in teams where team.Abbreviation == (string)e["homeTeam"] select team).First(), 
                    awayTeam: (from team in teams where team.Abbreviation == (string)e["awayTeam"] select team).First(), 
                    season: (int)e["season"], 
                    gameDate: (DateTime)e["gameDate"]
                )
            );
        return Events;
    }
    public static List<BookOdds> LoadBookOdds(List<Team> teams, List<Event> events)
    {
        string BookOddsDataPath = "./data/BookOdds.json";
        string JsonBookOdds = File.Exists(BookOddsDataPath) ? File.ReadAllText(BookOddsDataPath) : "[]";
        List<BookOdds> SportsBookBets = [];
        JsonArray bookOdds = (JsonArray)JsonNode.Parse(JsonBookOdds);

        foreach(var gameOdds in bookOdds)
        {
            Event Game = (from game in events where game.ID == (int)gameOdds["gameId"] select game).First();
            JsonArray Markets = (JsonArray)gameOdds["markets"];
            foreach(var market in Markets)
            {
                Market MarketType = (Market)Enum.Parse(typeof(Market), (string)market["marketType"]);
                decimal? line = market?["line"] != null ? (decimal)market["line"] : null;
                SportsBookBets.Add(
                    new BookOdds(
                        id: (int)market["id"],
                        game: Game,
                        market: MarketType, 
                        line: line,
                        selections: MarketType switch {
                            Market.Total => [
                                new TotalSelection(odds: (int)market["selections"][0]["odds"], side: (TotalSelectionSideType)Enum.Parse(typeof(TotalSelectionSideType), (string)market["selections"][0]["side"])), 
                                new TotalSelection(odds: (int)market["selections"][1]["odds"], side: (TotalSelectionSideType)Enum.Parse(typeof(TotalSelectionSideType), (string)market["selections"][1]["side"]))
                            ],
                            Market.Moneyline => [
                                new MoneylineSelection(team: (from team in teams where team.Abbreviation == (string)market["selections"][0]["team"] select team).First(), odds: (int)market["selections"][0]["odds"]),
                                new MoneylineSelection(team: (from team in teams where team.Abbreviation == (string)market["selections"][1]["team"] select team).First(), odds: (int)market["selections"][1]["odds"]),
                            ],
                            Market.Spread => [
                                new SpreadSelection(team: (from team in teams where team.Abbreviation == (string)market["selections"][0]["team"] select team).First(), odds: (int)market["selections"][0]["odds"], line: (decimal)market["selections"][0]["line"]),
                                new SpreadSelection(team: (from team in teams where team.Abbreviation == (string)market["selections"][1]["team"] select team).First(), odds: (int)market["selections"][1]["odds"], line: (decimal)market["selections"][1]["line"]),
                            ],
                            _ => []
                        }             
                    )
                );
            }
            
        }
            
        return SportsBookBets;
    }
}