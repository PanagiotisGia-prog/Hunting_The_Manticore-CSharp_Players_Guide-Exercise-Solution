# Hunting The Manticore

A small console game exercise from *The C# Player's Guide* book.

In this game, you command a cannon to hunt the mythical Manticore before it destroys the city of Consolas.

## Features

- Text-based battle flow with a turn-based cannon attack system
- Cannon range guessing mechanic with over/under/direct hit feedback
- Special attack types based on the current round
- Colorful console output using Spectre.Console

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

## Build and run

From the project directory:

```powershell
dotnet build
dotnet run --project HuntingTheManticore.csproj
```

## How to play

1. Run the game.
2. Enter your commander name.
3. Each round, choose a cannon range between 0 and 100.
4. Try to match the hidden Manticore distance to hit it and reduce its health.
5. If the city's health or Manticore's health reaches zero first, the game ends.

## License

This project is licensed under the MIT License.

## Credits
This project is made by Panagiotis Giannou
