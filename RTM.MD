# Requirements Traceability Matrix (RTM)

This matrix traces every functional and architectural requirement from the Game Design Document (Lesson 00) and incremental milestones (Lessons 01–10 + Bonus) to its implementing classes/methods and verifying xUnit tests.

| Req ID | Requirement Description | Lesson | Implementing Class / Method(s) | Verifying Test Class & Method(s) |
| :--- | :--- | :--- | :--- | :--- |
| **REQ-01** | Interconnected dungeon rooms with reciprocal directional links (`NORTH`, `SOUTH`, `EAST`, `WEST`) and validation against self/duplicate links. | Lesson 01 | `Room.Connect`, `Room.GetNeighbor`, `Room.GetReciprocalDirection` | `RoomTests`, `RoomConnectionTests` |
| **REQ-02** | Player movement tracking `CurrentRoom` and rejecting invalid directions or missing exits. | Lesson 01 | `Player.CurrentRoom`, `Player.TryMove` | `PlayerTests.TryMove_*` |
| **REQ-03** | Case-insensitive, whitespace-trimmed command normalization and EOF (`null`) handling. | Lesson 01 | `Program.NormalizeInput` | `InputTests.NormalizeInput_*` |
| **REQ-04** | Collectible items stored in rooms and player inventory with case-insensitive lookup and encapsulated read-only views. | Lesson 02 | `Item`, `Room.PlaceItem`, `Room.RemoveItem`, `Room.FindItem`, `Player.TryTake`, `Player.TryDrop` | `ItemTests`, `TakeTests` |
| **REQ-05** | Dark rooms hide descriptions/exits/items, block `TAKE` and forward travel, and allow retreat to `PreviousRoom` only if lit. | Lesson 03 | `Room.IsDark`, `Player.CanRetreatInDarkness`, `Program.ShowRoom` | `DarknessTests` |
| **REQ-06** | Entering or remaining in an unlit Grue lair kills the player (`IsAlive = false`) and terminates gameplay. | Lesson 03 | `Room.HasGrue`, `Player.CheckGrue` | `GrueTests` |
| **REQ-07** | Polymorphic `ICommand` architecture dispatching all commands cleanly without hardcoded `if/else` chains in `Main`. | Lesson 04 | `ICommand`, `GoCommand`, `LookCommand`, `TakeCommand`, `DropCommand`, `InventoryCommand`, `QuitCommand`, `Program.CreateCommands` | `CommandTests` |
| **REQ-08** | Collectible `Lamp` item toggled via `TURN_ON`/`TURN_OFF` dynamically illuminates dark rooms when carried or dropped. | Lesson 05 | `Lamp`, `Room.IsLitFor`, `Player.HasLitLamp`, `Player.TryTurnOnLamp`, `Player.TryTurnOffLamp`, `TurnOnCommand`, `TurnOffCommand` | `LampTests` |
| **REQ-09** | Shared `Door` barriers block movement until unlocked with a matching `Key` (`KeyId`) via `UNLOCK <direction>`. | Lesson 06 | `Door`, `Key`, `Room.GetDoor`, `Player.TryUnlockDoor`, `UnlockCommand` | `DoorTests` |
| **REQ-10** | Interactive `Lever` puzzle mechanics pulled via `PULL <lever name>` unlock linked doors and prevent repeat pulls. | Lesson 07 | `Lever`, `Room.AddLever`, `Room.FindLever`, `Player.TryPullLever`, `PullCommand` | `PuzzleTests` |
| **REQ-11** | Abstract `Actor` base class shared by `Player` and `Enemy` supporting turn-based `ATTACK` combat and counterattacks. | Lesson 08 | `Actor`, `Enemy`, `Room.AddEnemy`, `Room.FindEnemy`, `Player.TryAttack`, `AttackCommand` | `CombatTests` |
| **REQ-12** | Equippable `Weapon` items boost `TotalAttackPower` (`EQUIP`) and consumable `Potion` items restore HP up to `MaxHealth` (`USE`). | Lesson 09 | `Weapon`, `Potion`, `Player.TryEquip`, `Player.TryUseItem`, `EquipCommand`, `UseCommand` | `EquipmentTests` |
| **REQ-13** | Locked `TreasureChest` opened via `OPEN` with matching `Key` grants the **Crown of Dawn** and triggers victory (`HasWon`). | Lesson 10 | `TreasureChest`, `Player.HasWon`, `Player.TryOpenContainer`, `OpenCommand` | `VictoryTests` |
| **REQ-BONUS** | Fog-of-war ASCII dungeon map displaying explored rooms and current player position via `MAP`. | Bonus | `Player.VisitedRooms`, `MapCommand`, `Program.ShowMap` | `MapTests` |
