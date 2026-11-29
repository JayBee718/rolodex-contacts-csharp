/*
 * Name: Jerald Bradley
 * Date: 11/28/2026
 * Assignment: SDC320 Project Week 3
 * Purpose: BusinessContact class represents a business contact and stores the company detail.
 */

// Inheritance: BusinessContact uses the shared name and contact details from Contact.
public class BusinessContact : Contact
{
    public string Company { get; }
    public override string ContactType => "Business";
    // Abstraction and polymorphism: implements the base class requirement.
    protected override string GetAdditionalInformation()
    {
        return $"Company: {Company}";
    }

    // Overload accepts a name and type-specific detail when phone/email are unknown.
    public BusinessContact(string firstName, string lastName, string company)
        : base(firstName, lastName)
    {
        Company = company;
    }

    // Full constructor passes shared information to the base constructor.
    public BusinessContact(string firstName, string lastName, string phone, string email,
        string company) : base(firstName, lastName, phone, email)
    {
        Company = company;
    }
}
