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

    public void PrintOdds()
    {
        Console.WriteLine($"ID: {ID}\nMarket: {Market}");
        if(Market != Market.Moneyline) Console.WriteLine($"Line: {Line}");
        foreach(Selection selection in Selections){
            string option = "";
            if(selection.GetType() == typeof(MoneylineSelection)){
                option = (selection as MoneylineSelection).Team.Abbreviation;
            } else if (selection.GetType() == typeof(TotalSelection)){
                option = (selection as TotalSelection).Side.ToString();
            } else if (selection.GetType() == typeof(SpreadSelection))
            {
                option = $"{(selection as SpreadSelection).Team.Abbreviation}, line {(selection as SpreadSelection).Line}";
            }
            Console.WriteLine($"{option}, odds: {selection.Odds} ");
        }
        Console.WriteLine("\n");
    }
}
