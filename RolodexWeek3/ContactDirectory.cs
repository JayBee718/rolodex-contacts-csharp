/*
 * Name: Jerald Bradley
 * Date: 11/28/2026
 * Assignment: SDC320 Project Week 3
 * Purpose: ContactDirectory class stores contacts in memory and searches by last-name initial.
 */

using System;
using System.Collections.Generic;

public class ContactDirectory : IContactDirectory
{
    // Private access protects the backing list from direct modification.
    private readonly List<Contact> contacts;

    // Parameterless overload creates an empty directory.
    public ContactDirectory() : this(Array.Empty<Contact>())
    {
    }

    // Parameterized constructor copies the supplied contacts into private storage.
    public ContactDirectory(IEnumerable<Contact> contacts)
    {
        this.contacts = new List<Contact>(contacts);
    }

    public IEnumerable<Contact> GetAll()
    {
        return contacts.AsReadOnly();
    }

    public IEnumerable<Contact> FindByLastInitial(char initial)
    {
        string prefix = initial.ToString();

        foreach (Contact contact in contacts)
        {
            if (contact.LastName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                yield return contact;
            }
        }
    }
}
