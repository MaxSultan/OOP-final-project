namespace SportsBook;
public static class ValidationService
{
    public static bool IsBetValid(Event game, Wallet wallet, decimal stake, BetSlip slip, int betId) => !IsEventSettled(game) && !IsStakeLargerThanBankroll(wallet, stake) && !IsBetOnBetSlip(slip, betId);
    private static bool IsEventSettled(Event game) => game.Settled;
    private static bool IsStakeLargerThanBankroll(Wallet wallet, decimal stake) => stake > wallet.Bankroll;
    private static bool IsBetOnBetSlip(BetSlip slip, int betId) => (from bet in slip.Bets where bet.BookOdds.ID == betId select bet).Any();
}