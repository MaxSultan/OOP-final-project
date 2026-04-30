# Bet Slip + Settlement Engine

Goal: Mini sportsbook client

Core functionality:
- Create bets (moneyline, spread, over/under)
- Validate betting rules
- Calculate payouts from odds
- Settle bets based on game outcomes
- Track bankroll
- Maintain betting history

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


## Presentation Layer
- Book Odds collection
- User Details
- Create Bet
- View BetSlip
- Create Simulation

## What we would do if we had more time
- add user sign in so its dynamic
- combine bets into parlays
- better messaging on why bets are invalid
- completed events log
- available bets filtering and sorting

## Categories of problems we solved
- Matching user input to a list of predefined actions
- Validating input for dynamic types
- Subscribing to Events in Wallets

## Challenges I faced
- High coupling in OOP
- getting events to work correctly
- inheritance with Selection being the wrong design choice
- Bet design is flawed (Line exists on the bet object, but is only used in totals, line in spread is related to the selection)

# C# Features used
- Events subscriptions and IDisposable Implementation
- Inheritance
- Polymorphism -- Overriding ToString
- Inheritance (Selection and superSelections)
- JSON loading 
- language features -- loops, switch expressions
- query expressions
- classes, static classes, interface implementation, records

## Manual tests
- [ ] As a user i can view available bets
- [ ] As a user i can view my profile
- [ ] As a user i can place a Total bet
- [ ] As a user i can place a Moneyline bet
- [ ] As a user i can place a Spread bet
- [ ] As a user i cannot place a a bet more than my bankroll
- [ ] As a user i cannot place the same bet twice
- [ ] As a user i cannon place a bet on a settled event
- [ ] As a user I can view my bet history
    - [ ] bets that havent settled should show projected winnings
    - [ ] losing bets should show negative payout in red
    - [ ] winning bets should show payout in green

There should be a clear separation of user interaction from business logic. 
We may not care about testing the user interaction, but we definitely care about testing business logic.