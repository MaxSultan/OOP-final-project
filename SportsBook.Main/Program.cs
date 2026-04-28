using System.ComponentModel.Design;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using SportsBook;

static void Main()
{
    
    List<Team> Teams = SportsBookData.LoadTeams();
    List<Event> Events = SportsBookData.LoadEvents(Teams);
    List<BookOdds> BookOdds = SportsBookData.LoadBookOdds(teams: Teams, events: Events);
    for(int i = 0; i < BookOdds.Count(); i++)
        BookOdds[i].PrintOdds(i);
}

Main();

public static class SportsBookData
{
    public static List<Team> LoadTeams()
    {
        List<Team> Teams = [];
        string TeamsDataPath = "./data/Team.json";
        // load Teams JSON
        string JsonTeams = File.Exists(TeamsDataPath) ? File.ReadAllText(TeamsDataPath) : "[]";
        JsonArray teams = (JsonArray)JsonNode.Parse(JsonTeams);

        foreach(var team in teams)
            Teams.Add(
                new Team(
                    id: (int)team["id"], 
                    name: (string)team["name"], 
                    abbreviation: (string)team["abbreviation"], 
                    city: (string)team["city"], 
                    state: (string)team["state"], 
                    conference: (Conference)Enum.Parse(typeof(Conference), (string)team["conference"]), 
                    division: (Division)Enum.Parse(typeof(Division), (string)team["division"])
                )
            );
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
                        game: Game,
                        market: MarketType, 
                        line: line,
                        selections: MarketType != Market.Total ? 
                        [
                            new TeamSelection(team: (from team in teams where team.Abbreviation == (string)market["selections"][0]["team"] select team).First(), odds: (int)market["selections"][0]["odds"]),
                            new TeamSelection(team: (from team in teams where team.Abbreviation == (string)market["selections"][1]["team"] select team).First(), odds: (int)market["selections"][1]["odds"]),
                        ] : 
                        [
                            new TotalSelection(odds: (int)market["selections"][0]["odds"], side: (TotalSelectionSideType)Enum.Parse(typeof(TotalSelectionSideType), (string)market["selections"][0]["side"])), 
                            new TotalSelection(odds: (int)market["selections"][1]["odds"], side: (TotalSelectionSideType)Enum.Parse(typeof(TotalSelectionSideType), (string)market["selections"][1]["side"]))
                        ]
                    )
                );
            }
            
        }
            
        return SportsBookBets;
    }
}