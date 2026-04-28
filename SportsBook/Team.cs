public class Team
{
    public string Name {get; private set;}
    string City;
    string State;
    int ID;
    public string Abbreviation {get; private set;}
    Division Division;
    Conference Conference;

    public Team(int id, string name, string abbreviation, string city, string state, Conference conference, Division division)
    {
        Name = name;
        City = city;
        State = state;
        ID = id;
        Abbreviation = abbreviation;
        Division = division;
        Conference = conference;
    }
}