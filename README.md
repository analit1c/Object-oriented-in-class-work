# The Arena Manager

A small C# console game demonstrating classes and objects.

## Run

Requires the .NET 8 SDK. From this folder, run:

```bash
dotnet run
```

## Menu

- List all five heroes and their stats
- Choose two heroes for a duel; attacks use random damage variation from -5 to +5
- Heal every hero back to their starting health
- Find the hero with the most wins
- Exit

The `Hero` class is in its own file and exposes the requested fields and methods. The program uses an object array, `while`, `for`, `switch`, and `int.TryParse` for input validation.

