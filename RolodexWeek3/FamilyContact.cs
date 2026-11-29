/*
 * Name: Jerald Bradley
 * Date: 11/28/2026
 * Assignment: SDC320 Project Week 3
 * Purpose: FamilyContact class represents a family contact and stores the relationship detail.
 */

// Inheritance: FamilyContact uses the shared name and contact details from Contact.
public class FamilyContact : Contact
{
    public string Relationship { get; }
    public override string ContactType => "Family";
    // Abstraction and polymorphism: implements the base class requirement.
    protected override string GetAdditionalInformation()
    {
        return $"Relationship: {Relationship}";
    }

    // Overload accepts a name and type-specific detail when phone/email are unknown.
    public FamilyContact(string firstName, string lastName, string relationship)
        : base(firstName, lastName)
    {
        Relationship = relationship;
    }

    // Full constructor passes shared information to the base constructor.
    public FamilyContact(string firstName, string lastName, string phone, string email,
        string relationship) : base(firstName, lastName, phone, email)
    {
        Relationship = relationship;
    }
}
