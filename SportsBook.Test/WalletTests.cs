namespace SportsBook.Test;
using SportsBook;
public class WalletTests
{
    Wallet wallet;
    Bet bet;
    Event game;
    Market market;
    TotalSelection winningSelection;
    TotalSelection loosingSelection;
    BookOdds bookOdds;

    [SetUp]
    public void Setup()
    {
        Team homeTeam = new Team(id: 1, name: "Arizona Cardinals", abbreviation: "ARI", city: "Glendale", state: "Arizona", conference: Conference.NFC, division: Division.West);
        Team awayTeam = new Team(id: 2, name: "Atlanta Falcons", abbreviation: "ATL", city: "Atlanta", state: "Georgia", conference:  Conference.NFC, division: Division.South);
        game = new Event(homeTeam: homeTeam, awayTeam: awayTeam, season: 2027, id: 1, gameDate: DateTime.Now);
        market = Market.Total;
        winningSelection = new TotalSelection(odds: -110, side: TotalSelectionSideType.Under);
        loosingSelection = new TotalSelection(odds: +150, side: TotalSelectionSideType.Over);
        bookOdds = new BookOdds(
            id: 1, 
            game: game, 
            market: market,
            line: 104,  // we randomly select 2 numbers under 52 so this will always hit
            selections: [winningSelection, loosingSelection]
        );
        wallet = new Wallet(1000);
    }

    [Test]
    public void PlacingABetDecreasesBankroll()
    {
        decimal initialBankroll = wallet.Bankroll;
        wallet.PlaceBet(500);
        Assert.True(initialBankroll > wallet.Bankroll);
    }

    [Test]
    public void WinningBetIncreasesBankroll()
    {
        bet = new Bet(
            game: game,
            market: market,
            selection: winningSelection,
            stake: 500,
            line: bookOdds.Line,
            bookOdds: bookOdds,
            odds: winningSelection.Odds
        );
        decimal initialBankroll = wallet.Bankroll;
        wallet.AddBetListner(bet);
        game.GamePlayed();
        Assert.True(wallet.Bankroll > initialBankroll);
    }

    [Test]
    public void LosingABetHasNoBankrollEffectAfterInitialCostToPlace()
    {
        decimal initialBankroll = wallet.Bankroll;
        bet = new Bet(
            game: game,
            market: market,
            selection: loosingSelection,
            stake: 500,
            line: bookOdds.Line,
            bookOdds: bookOdds,
            odds: winningSelection.Odds
        );
        wallet.AddBetListner(bet);
        Assert.AreEqual(wallet.Bankroll, initialBankroll);
    }

    [TearDown]

    public void Cleanup()
    {
        wallet.Dispose();
        bet.Dispose();
    }
}