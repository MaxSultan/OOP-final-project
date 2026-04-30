namespace SportsBook.Test;
using SportsBook;
public class ValidationServiceTests
{
    User user;
    Bet bet;
    Event game;
    Market market;
    TotalSelection winningSelection;
    TotalSelection loosingSelection;
    BookOdds bookOdds;

    [SetUp]
    public void Setup()
    {
        user = new User(wallet: new Wallet(1000), firstName: "Test", lastName: "User", betslip: new BetSlip());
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
    }

    [Test]
    public void SettledEvent()
    {
        game.GamePlayed();
        Assert.False(ValidationService.IsBetValid(game: game, wallet: user.Wallet, stake: 100, slip: user.BetSlip, betId: bookOdds.ID));
    }

    [Test]
    public void StakeLargerThanBankroll()
    {
        decimal invalidStake = 10000;
        Assert.False(ValidationService.IsBetValid(game: game, wallet: user.Wallet, stake: invalidStake, slip: user.BetSlip, betId: bookOdds.ID));
    }

    [Test]
    public void BetExistsOnBetSlip()
    {
        user.CreateBet(selectedBet: bookOdds, stake: 100, selection: winningSelection);
        Assert.False(ValidationService.IsBetValid(game: game, wallet: user.Wallet, stake: 100, slip: user.BetSlip, betId: bookOdds.ID));
    }

    [Test]
    public void ValidBet()
    {
        Assert.True(ValidationService.IsBetValid(game: game, wallet: user.Wallet, stake: 100, slip: user.BetSlip, betId: bookOdds.ID));
    }

    [TearDown]

    public void Cleanup()
    {
        user.Wallet.Dispose();
        bet?.Dispose();
    }
}