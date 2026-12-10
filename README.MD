# AdventureGame — C# Console Dungeon Crawler

A text-based object-oriented dungeon adventure game built in C# (.NET 10) with an xUnit automated test suite. Explore interconnected rooms, manage inventory, illuminate dark chambers, solve lever and key puzzles, battle dungeon enemies, equip weapons, use healing potions, and claim the **Crown of Dawn** to win.

## Project Structure

```text
AdventureGame/
├── AdventureGame.slnx
├── README.MD
├── RTM.MD
├── src/
│   └── AdventureGame/          # Core game logic, domain models, and ICommand implementations
└── tests/
    └── AdventureGame.Tests/    # xUnit unit and integration test suites
```

## Prerequisites

- [.NET 10.0 SDK](https://microsoft.com) or later

## Build, Run, and Test

Run all commands from the repository root (`AdventureGame/`):

```bash
# Build the solution
dotnet build

# Run all xUnit tests
dotnet test

# Play the game
dotnet run --project src/AdventureGame
```

## Available Commands

Commands are case-insensitive and whitespace-normalized:

| Command | Arguments | Description |
| :--- | :--- | :--- |
| `GO` | `<NORTH\|SOUTH\|EAST\|WEST>` | Move to an adjacent room if the exit exists, is lit (or retreating), and is unlocked. |
| `LOOK` | *(none)* | Inspect the current room's description, exits, doors, enemies, levers, and items. |
| `TAKE` | `<item name>` | Pick up an item in the current room (requires light). |
| `DROP` | `<item name>` | Drop an item from inventory into the current room (unequips if equipped). |
| `INVENTORY` | *(none)* | Display current HP, total attack power, and carried items. |
| `TURN_ON` | `<lamp name>` | Light a lamp in inventory or the current room. |
| `TURN_OFF` | `<lamp name>` | Extinguish a lit lamp (triggers Grue hazard if in a dark Grue lair). |
| `UNLOCK` | `<direction>` | Unlock a locked door using a matching `Key` in inventory. |
| `PULL` | `<lever name>` | Pull a room lever to trigger its linked door mechanism. |
| `ATTACK` | `<enemy name>` | Strike an enemy; surviving enemies counterattack. |
| `EQUIP` | `<weapon name>` | Equip a `Weapon` from inventory to increase `TotalAttackPower`. |
| `USE` | `<item name>` | Consume a `Potion` to restore HP or activate a `Lamp`. |
| `OPEN` | `<container name>` | Unlock and open a `TreasureChest` using its matching `Key`. |
| `MAP` | *(none)* | *(Bonus)* Display an ASCII map of discovered rooms and current player position. |
| `QUIT` | *(none)* | Exit the game cleanly. |

## Architecture & OOP Design

- **Encapsulation:** Room connections, door lock states, inventories, health bounds, and lever states are mutated strictly through validated domain methods (`Room.Connect`, `Door.TryUnlock`, `Player.TryTake`, `Actor.TakeDamage`).
- **Inheritance:** `Actor` serves as an abstract base class for `Player` and `Enemy`; `Item` serves as the base class for `Lamp`, `Key`, `Weapon`, `Potion`, and `TreasureChest`.
- **Polymorphism:** All 15 player actions implement `ICommand` and are dispatched uniformly through `Program.FindCommand` and `command.Execute(...)`.
- **Abstraction:** `Program` delegates domain rules and invariant checks to `Player`, `Room`, and entity classes rather than coupling console I/O to state mutations.
