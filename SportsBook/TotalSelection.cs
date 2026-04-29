namespace SportsBook;
public class TotalSelection : Selection
{
    public TotalSelectionSideType Side {private set; get;}
    public TotalSelection(int odds, TotalSelectionSideType side): base(odds)
    {
        Side = side;
    }

    public override string ToString()
    {
        return $"Team: {Side.ToString()}, Odds: {base.Odds}";
    }
}

public enum TotalSelectionSideType { Under, Over }