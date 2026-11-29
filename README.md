# Rolodex Week 3

Jerald Bradley — SDC320L

Run with the .NET 8 SDK from this folder using `dotnet run`.

## Demo

- Enter 1 to display six fictional contacts. The first three use full constructors. The next three use shorter constructors, which supply "Not provided" for missing phone and email.
- Enter 2, then lowercase b to display Bennett and both Brooks contacts.
- Enter 2, then z to see the no-match message.
- Enter 0 to exit.

## Concepts in the code

- Abstraction — Contact is abstract and declares protected abstract GetAdditionalInformation(). Each derived class implements it. ToString() uses the derived result through the existing ExtraInformation property.
- Constructors — all contact types provide full and shorter constructors. Contact provides protected constructor overloads. The shorter overload creates ContactDetails with its parameterless constructor. ContactDetails and ContactDirectory demonstrate this(...) constructor chaining.
- Access specifiers — public read-only properties expose information for display and searching. Protected constructors and formatting members support inheritance. The directory's list and console helper methods are private.
- Composition — each Contact creates its ContactDetails object.
- Interface — ContactDirectory implements IContactDirectory.
- Polymorphism — one display loop handles all three derived types.

The shorter constructors represent contacts whose names and relationship/company are known while phone and email are still unavailable. The original full constructor signatures and Week 2 menu operations remain supported.
