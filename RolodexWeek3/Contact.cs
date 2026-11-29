/*
 * Name: Jerald Bradley
 * Date: 11/28/2026
 * Assignment: SDC320 Project Week 3
 * Purpose: Contact class defines the information shared by all contact types.
 */

// Abstraction: only specific contact types can be instantiated.
public abstract class Contact
{
    // Public getters allow display and searching while preventing outside changes.
    public string FirstName { get; }
    public string LastName { get; }
    public ContactDetails Details { get; }
    public abstract string ContactType { get; }
    // Protected access keeps formatting details available to subclasses.
    protected virtual string ExtraInformation => GetAdditionalInformation();

    // Abstract method requires every contact type to provide its own details.
    protected abstract string GetAdditionalInformation();

    // Overloaded constructor supplies defaults for unavailable contact details.
    protected Contact(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
        Details = new ContactDetails();
    }

    // Protected constructor initializes shared state when a derived object is created.
    protected Contact(string firstName, string lastName, string phone, string email)
    {
        FirstName = firstName;
        LastName = lastName;

        // Composition: each contact creates and owns its contact details.
        Details = new ContactDetails(phone, email);
    }

    public override string ToString()
    {
        // Polymorphism: each derived contact supplies ContactType and ExtraInformation.
        return $"{FirstName} {LastName} ({ContactType})\n" +
               $"Phone: {Details.Phone}\nEmail: {Details.Email}\n{ExtraInformation}";
    }
}
