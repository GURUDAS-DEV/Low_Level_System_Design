# OOP relationships

How the four relationship examples in this repo differ.

| Relationship | Meaning | Example here |
| --- | --- | --- |
| Association | Objects know about each other but live independently | An `Appointment` links a `Doctor`, a `Patient` and a `Room` |
| Aggregation | A whole groups parts that can exist without it | A `Playlist` holds `Song` objects created elsewhere |
| Composition | A whole owns its parts, and they share its lifetime | A `House` and its `Room` objects |
| Dependency | An object uses another only for the length of a call | `TicketBookingService.BookTicket` receives its helpers as parameters |

## Aggregation or composition?

Ask who controls the lifetime of the part. Deleting a playlist should not delete its songs, so that is aggregation. A room has no meaning without its house, so that is composition.

In the current `Composition` example, rooms are created in `Main` and passed to `AddRooms`, so the code itself looks like aggregation. Creating the `Room` inside `House` would make the ownership explicit.
