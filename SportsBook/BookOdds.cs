namespace SportsBook;

public class BookOdds
{
    public Event Event {private set; get;}
    public Market Market {private set; get;}
    public decimal? Line {private set; get;}
    public Selection[] Selections {private set; get;} = new Selection[2]; 

    public int ID {private set; get;}

    public BookOdds(Event game, Market market, decimal? line, Selection[] selections, int id)
    {
        ID = id;
        Event = game;
        Market = market;
        if(Market != Market.Moneyline && line != null)
        {
            Line = line;
        }
        Selections[0] = selections[0];
        Selections[1] = selections[1];
    }

    public override string ToString()
    {
        string result = "";
        result += $"ID: {ID}\nMarket: {Market}\n";
        if(Line != null) result += $"Line: {Line}\n";
        foreach(Selection selection in Selections){
            string option = selection.GetType() switch
            {
                Type t when t == typeof(MoneylineSelection) => (selection as MoneylineSelection).Team.Abbreviation,
                Type t when t == typeof(TotalSelection) => (selection as TotalSelection).Side.ToString(),
                Type t when t == typeof(SpreadSelection) => $"{(selection as SpreadSelection).Team.Abbreviation}, line {(selection as SpreadSelection).Line}",
                _ => ""
            };
            result += $"{option}, odds: {selection.Odds}\n";
        }
        return result;
    }
}
