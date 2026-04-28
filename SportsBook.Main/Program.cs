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
    foreach(var team in Teams)
        Console.WriteLine(team.Name);
    // create Teams Objects
    // Load Events JSON
    // Create Events JSON
    // For each Event -> Market Type combination Create a BookOdds

    // Show all BookOdds
}

Main();