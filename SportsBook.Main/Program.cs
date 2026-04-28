using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using SportsBook;

static void Main()
{
    List<Team> CreateTeams()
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
    List<Team> Teams = CreateTeams();
    // create Teams Objects
    // Load Events JSON
    // Create Events JSON
    string EventsDataPath = "./data/Events.json";
    string JsonEvents = File.Exists(EventsDataPath) ? File.ReadAllText(EventsDataPath) : "[]";
    List<Event> Events = [];
    JsonArray events = (JsonArray)JsonNode.Parse(JsonEvents);

        foreach(var e in events)
            Events.Add(
                new Event(
                    id: (int)e["id"], 
                    homeTeam: (from team in Teams where team.Abbreviation == (string)e["homeTeam"] select team).First(), 
                    awayTeam: (from team in Teams where team.Abbreviation == (string)e["awayTeam"] select team).First(), 
                    season: (int)e["season"], 
                    gameDate: (DateTime)e["gameDate"]
                )
            );

    foreach(var e in Events)
        Console.WriteLine($"{e.HomeTeam.Name} vs {e.AwayTeam.Name} on {e.GameDate}");
    // For each Event -> Market Type combination Create a BookOdds

    // Show all BookOdds
}

Main();