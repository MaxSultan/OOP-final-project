using System.ComponentModel.Design;

namespace SportsBook;

public class BookOdds
{
    Event Event;
    public Market Market {private set; get;}
    decimal? Line;
    public Selection[] Selections {private set; get;} = new Selection[2]; 

    public BookOdds(Event game, Market market, decimal? line, Selection[] selections)
    {
        Event = game;
        Market = market;
        if(Market != Market.Moneyline && line != null)
        {
            Line = line;
        }
        Selections[0] = selections[0];
        Selections[1] = selections[1];
    }

    public void PrintOdds(int index)
    {
        Console.WriteLine($"{index}: Bet Market: {Market}");
        foreach(Selection selection in Selections){
            string option = "";
            if(selection.GetType() == typeof(TeamSelection)){
                option = (selection as TeamSelection).Team.Abbreviation;
            } else if (selection.GetType() == typeof(TotalSelection)){
                option = (selection as TotalSelection).Side.ToString();
            }
            Console.WriteLine($"{option}, odds: {selection.Odds} ");
        }
        Console.WriteLine("\n");
    }
}
