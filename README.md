# Low Level System Design

C# examples written while learning low level design: OOP relationships, design principles and the classic design patterns. Each folder is a small, separate console project.

## Contents

| Topic | Folders |
| --- | --- |
| OOP basics | [Enums](Enums), [association](association), [aggregation](aggregation), [Composition](Composition), [Dependency](Dependency) |
| Principles | [DRY](DRY), [YAGNI](YAGINI) |
| SOLID | [Single responsibility](SOLID.S), [Open/closed](SOLID.O), [Interface segregation](SOLID.I) |
| Creational patterns | [Singleton](DesignPattern/Creational/Singleton), [Builder](DesignPattern/Creational/Builder), [Abstract factory](DesignPattern/Creational/AbstractFactoryExercise), [Prototype](DesignPattern/Creational/PrototypeExercise) |
| Structural patterns | [Adapter](DesignPattern/Structural/Adapter), [Facade](DesignPattern/Structural/Facade), [Proxy](DesignPattern/Structural/proxy), [Flyweight](DesignPattern/Structural/FlyWeight) |

## Running an example

Install the .NET 10 SDK, then pass the project folder to `dotnet run`:

```sh
dotnet run --project DesignPattern/Structural/Facade
```

## Notes

- [OOP relationships compared](docs/OOP_RELATIONSHIPS.md)
- [DRY](DRY/DRY.Md)
