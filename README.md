# Rolodex Contacts

A C# console application developed by Jerald Bradley for SDC320. The application manages business, family, and friend contacts while demonstrating object-oriented programming concepts.

## Phase 4 Features

- Store contacts in an SQLite database.
- Add business, family, and friend contacts.
- Display all contacts or retrieve an individual contact by ID.
- Search by the first letter of a last name, regardless of capitalization.
- Update contact information.
- Delete contacts with confirmation.
- Retain saved changes after restarting the application.

Three fictional sample contacts are added when the database table is first created.

## Requirements

- .NET 8 SDK
- Internet access for the initial NuGet package restore

The project uses Microsoft.Data.Sqlite 8.0.11.

## Run the Application

Open a terminal in the repository folder containing `Rolodex.csproj` and run:

```bash
dotnet run
```

The application creates `rolodex.db` in the working directory and displays its full path.

To use a different database file:

```bash
dotnet run -- demo.db
```

## Menu Options

| Selection | Action |
|---|---|
| `1` | Display all contacts |
| `2` | Search by last-name initial |
| `3` | Add a contact |
| `4` | Update a contact |
| `5` | Delete a contact |
| `6` | View a contact by ID |
| `0` | Exit |

Use the database ID displayed with each contact when viewing, updating, or deleting a record.

During an update, press Enter to keep an existing value. The contact type stays the same. Enter `Y` to confirm a deletion.

## Quick Demo

1. Enter `1` to display the sample contacts.
2. Enter `3` and follow the prompts to add a contact.
3. Note the assigned contact ID.
4. Exit and restart the application.
5. Enter `6` and provide that ID to confirm the contact was saved.
6. Use `4` to update the contact or `5` to delete it.

## Object-Oriented Design

- **Abstraction** — The abstract `Contact` class defines shared information and requires each derived class to implement `GetAdditionalInformation()`.
- **Inheritance** — `BusinessContact`, `FamilyContact`, and `FriendContact` inherit from `Contact`.
- **Composition** — Each contact owns a `ContactDetails` object containing its phone number and email.
- **Interfaces** — `IContactDirectory` defines lookup operations. `IContactRepository` extends it with persistent CRUD operations.
- **Polymorphism** — One display loop handles all contact types, and the database repository restores records as the appropriate derived objects.
- **Constructors** — Full and shorter contact constructors support different amounts of available information.
- **Access specifiers** — Public read-only properties expose contact information, protected members support inheritance, and private helpers manage internal operations.

## Database Design

The `Contacts` table contains:

| Column | Information |
|---|---|
| `Id` | Automatically assigned primary key |
| `ContactType` | Business, Family, or Friend |
| `FirstName` | Contact’s first name |
| `LastName` | Contact’s last name |
| `Phone` | Phone number |
| `Email` | Email address |
| `TypeDetail` | Company, family relationship, or how the friend was met |

Database writes use parameterized SQL. Sample contacts are inserted only when the table is first created, so deleted records stay deleted after restarting.

## Development Milestones

- **Phase 1** — Console menu, inheritance, and composition.
- **Phase 2** — Interfaces, polymorphism, and last-name initial searching.
- **Phase 3** — Abstract methods, constructor overloads, and access specifiers.
- **Phase 4** — SQLite storage and complete CRUD operations.

## Author

Jerald Bradley