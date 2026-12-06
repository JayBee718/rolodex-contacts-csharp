/*
 * Name: Jerald Bradley
 * Date: 12/05/2026
 * Assignment: SDC320 Project Week 4
 * Purpose: Opens the SQLite directory and runs the contact CRUD console menu.
 */

using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Jerald Bradley | Rolodex | Project Week 4 Database Interactions");
        Console.WriteLine("Welcome! Enter a menu number and press Enter.");
        Console.WriteLine("Contacts are saved automatically. Use the displayed ID to view, edit, or delete.");
        try
        {
            string path = Path.GetFullPath(args.Length > 0 ? args[0] : "rolodex.db");
            Console.WriteLine($"Database: {path}");
            // Interface abstraction separates the menu from SQLite implementation details.
            IContactRepository repository = new SqliteContactDirectory(path);
            RunMenu(repository);
        }
        catch (Exception exception) when (exception is SqliteException ||
            exception is IOException || exception is UnauthorizedAccessException ||
            exception is ArgumentException)
        {
            Console.WriteLine($"Unable to open the contact database: {exception.Message}");
        }
    }

    // Private helpers belong to this console and are hidden from other classes.
    private static void RunMenu(IContactRepository repository)
    {
        while (true)
        {
            Console.WriteLine("\n1. Display all contacts\n2. Search by last-name initial");
            Console.WriteLine("3. Add contact\n4. Update contact\n5. Delete contact\n6. View contact by ID\n0. Exit");
            Console.Write("Selection: ");
            string? selection = Console.ReadLine()?.Trim();
            try
            {
                switch (selection)
                {
                    case null:
                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;
                    case "1":
                        DisplayContacts(repository.GetAll());
                        break;
                    case "2":
                        string letter = ReadText("Last-name initial");
                        if (letter.Length != 1 || !char.IsLetter(letter[0]))
                            Console.WriteLine("Please enter one letter.");
                        else
                            DisplayContacts(repository.FindByLastInitial(letter[0]));
                        break;
                    case "3":
                        long newId = repository.Add(ReadContact());
                        Console.WriteLine($"Contact added. ID: {newId}");
                        break;
                    case "4":
                    case "5":
                    case "6":
                        ManageExisting(repository, selection);
                        break;
                    default:
                        Console.WriteLine("Please enter a menu number from 0 to 6.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("\nGoodbye!");
                return;
            }
            catch (SqliteException exception)
            {
                Console.WriteLine($"Database operation failed: {exception.Message}");
            }
        }
    }

    private static void ManageExisting(IContactRepository repository, string action)
    {
        string input = ReadText("Contact ID");
        if (!long.TryParse(input, out long id) || id <= 0)
        {
            Console.WriteLine("Please enter a positive contact ID.");
            return;
        }
        Contact? current = repository.GetById(id);
        if (current == null)
        {
            Console.WriteLine("Contact not found.");
            return;
        }
        DisplayContacts(new[] { current });
        if (action == "4")
        {
            Console.WriteLine("Press Enter to keep each current value. Contact type stays the same.");
            Contact replacement = ReadContact(current);
            Console.WriteLine(repository.Update(id, replacement) ? "Contact updated." : "Contact no longer exists.");
        }
        else if (action == "5")
        {
            if (ReadText("Delete this contact? Enter Y to confirm").Equals("y", StringComparison.OrdinalIgnoreCase))
                Console.WriteLine(repository.Delete(id) ? "Contact deleted." : "Contact no longer exists.");
            else
                Console.WriteLine("Deletion canceled.");
        }
    }

    private static Contact ReadContact(Contact? current = null)
    {
        string type = current?.ContactType ?? ReadType();
        string first = ReadText("First name", current?.FirstName);
        string last = ReadText("Last name", current?.LastName);
        string phone = ReadText("Phone", current?.Details.Phone);
        string email = ReadText("Email", current?.Details.Email);
        string detail = type switch
        {
            "Business" => ReadText("Company", (current as BusinessContact)?.Company),
            "Family" => ReadText("Relationship", (current as FamilyContact)?.Relationship),
            _ => ReadText("How we met", (current as FriendContact)?.HowWeMet)
        };
        // Derived constructors initialize the protected base constructor and owned ContactDetails.
        return type switch
        {
            "Business" => new BusinessContact(first, last, phone, email, detail),
            "Family" => new FamilyContact(first, last, phone, email, detail),
            _ => new FriendContact(first, last, phone, email, detail)
        };
    }

    private static string ReadType()
    {
        while (true)
        {
            string value = ReadText("Type (1 Business, 2 Family, 3 Friend)");
            switch (value)
            {
                case "1": return "Business";
                case "2": return "Family";
                case "3": return "Friend";
                default: Console.WriteLine("Please enter 1, 2, or 3."); break;
            }
        }
    }

    private static string ReadText(string label, string? current = null)
    {
        while (true)
        {
            Console.Write(current == null ? $"{label}: " : $"{label} [{current}]: ");
            string? input = Console.ReadLine();
            if (input == null) throw new EndOfStreamException();
            input = input.Trim();
            if (input.Length > 0) return input;
            if (current != null) return current;
            Console.WriteLine("Please enter a value.");
        }
    }

    private static void DisplayContacts(IEnumerable<Contact> contacts)
    {
        int count = 0;
        foreach (Contact contact in contacts)
        {
            // Abstract method dispatch supplies the correct type-specific information.
            Console.WriteLine($"\nID {contact.Id}\n{contact}");
            count++;
        }
        if (count == 0) Console.WriteLine("No contacts found.");
    }
}
