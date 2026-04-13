# Cee-Lo

A terminal-based implementation of the dice game Cee-Lo, written in C# (.NET 10).

## How to Play

Cee-Lo is a betting dice game for 2–6 players. Each player starts with $100 and bets each round. Players roll three dice until they get a scoring result.

### Scoring

| Roll | Result |
|------|--------|
| 4-5-6 | Instant win |
| Trips (e.g. 5-5-5) | Higher triple beats lower |
| Pair + odd die | Score = the non-matching die - higher is better |
| 1-2-3 | Instant lose |
| Anything else | No score — roll again |

### Round Flow

1. All active players place a bet.
2. Players take turns rolling.
3. Each player keeps rolling until they score or bust.
4. Highest score wins the pot. On a tie, tied players re-ante and roll off.
5. If everyone busts, the pot carries to the next game.

The game ends when only one player has money left, or players choose to stop.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Running

```bash
dotnet run --project cee-lo
```
