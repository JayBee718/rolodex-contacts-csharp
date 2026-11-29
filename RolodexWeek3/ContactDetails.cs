/*
 * Name: Jerald Bradley
 * Date: 11/28/2026
 * Assignment: SDC320 Project Week 3
 * Purpose: ContactDetails class stores the phone number and email address for a contact.
 */

public class ContactDetails
{
    public string Phone { get; }
    public string Email { get; }

    // Parameterless constructor chains to the parameterized constructor.
    public ContactDetails() : this("Not provided", "Not provided")
    {
    }

    // Public constructor allows a contact to create its owned details object.
    public ContactDetails(string phone, string email)
    {
        Phone = phone;
        Email = email;
    }
}
