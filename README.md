# Bet Slip + Settlement Engine

Goal: Mini sportsbook client

Core functionality:
- Create bets (moneyline, spread, over/under)
List of 32 NFL Teams 
Schedule of 1 week of upcoming games
Bets for each upcoming game

show existing BookOdds
filter existing BookOdds (optional)
Validate selections -- BetValidator
Create a bet from BookOdds -- create a User, Wallet, 
Subtract amount from bankroll
Add Bet to BetSlip
Show BetSlip
Show History

- Validate betting rules
event is not settled, 
event hasnt happened yet, 
stake is less than bankroll
no duplicates on same betslip


- Combine bets into parlays
validateParlay
Group Bets into Betslips

- Calculate payouts from odds

- Settle bets based on game outcomes
user wallet 

- Track bankroll
view wallet

- Maintain betting history
view betting history

## OOD

User
- has_one: wallet
- first_name
- last_name
- bet_history: has_many betslips
- username
- password

Wallet
- bankroll
- place_bet => copy BookOdds => Bet and adds to BetSlip

BookOdds
- current_odds
- has_one: Event
- has_one: Market
- has_many Selections

Selection
- Team/Side
- Odds

Bet
- has_one: Event
- has_one: Market
- selection: team or over/under depending on bet type
- stake: amount of money put in from user
- odds: 
- status: (pending/won/lost)
- payout: dollar amount

BetSlip
- has_many: bets
- parlayed: boolean -- should payout occur only if all bets hit

Event 
- home_team
- opposing_team
- settled: boolean -> have all bets been paid out from this event

Market (Moneyline/Spread/Total)

SettlementEngine
- pay_out
- update_bet_status

ValidationService
- BookOdds
- Wallet
- BetSlip
- isValidBet => 
event is not settled, 
event hasnt happened yet, (this will be hard to simulate -- lets postpone) 
stake is less than bankroll
no duplicates on same betslip
- isValidParlay
no duplicate selections
no mutually exclusive events


# Views

Book Odds collection
User Details
Create Bet
View BetSlip
Create Simulation


# Todos
add user sign in so its dynamic
Format dollar amounts


# Categories of problems we solved
Matching user input to a list of predefined actions
Validating input for dynamic types


# Manual tests

as a user i can view available bets
as a user i can place a Total bet
as a user i can place a Moneyline bet
as a user i can place a Spread bet
as a user i can view my profile
as a user I can view my bet history
