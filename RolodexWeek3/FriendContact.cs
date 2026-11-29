/*
 * Name: Jerald Bradley
 * Date: 11/28/2026
 * Assignment: SDC320 Project Week 3
 * Purpose: FriendContact class represents a friend contact and stores the how we met detail.
 */

// Inheritance: FriendContact uses the shared name and contact details from Contact.
public class FriendContact : Contact
{
    public string HowWeMet { get; }
    public override string ContactType => "Friend";
    // Abstraction and polymorphism: implements the base class requirement.
    protected override string GetAdditionalInformation()
    {
        return $"How we met: {HowWeMet}";
    }

    // Overload accepts a name and type-specific detail when phone/email are unknown.
    public FriendContact(string firstName, string lastName, string howWeMet)
        : base(firstName, lastName)
    {
        HowWeMet = howWeMet;
    }

    // Full constructor passes shared information to the base constructor.
    public FriendContact(string firstName, string lastName, string phone, string email,
        string howWeMet) : base(firstName, lastName, phone, email)
    {
        HowWeMet = howWeMet;
    }
}
