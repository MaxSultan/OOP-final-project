public class TotalSelection : Selection
{
    public TotalSelectionSideType Side {private set; get;}
    public TotalSelection(int odds, TotalSelectionSideType side): base(odds)
    {
        Side = side;
    }
}

public enum TotalSelectionSideType { Under, Over }