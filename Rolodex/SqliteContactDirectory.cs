/*
 * Name: Jerald Bradley
 * Date: 12/05/2026
 * Assignment: SDC320 Project Week 4
 * Purpose: Creates the SQLite contacts table and performs parameterized CRUD operations.
 */

using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

public class SqliteContactDirectory : IContactRepository
{
    // Private connection settings are implementation details of this repository.
    private readonly string connectionString;

    // Constructor receives the path so the same repository can use different database files.
    public SqliteContactDirectory(string databasePath)
    {
        connectionString = new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Contacts';";
        bool isNew = Convert.ToInt64(command.ExecuteScalar()) == 0;
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Contacts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ContactType TEXT NOT NULL CHECK(ContactType IN ('Business','Family','Friend')),
                FirstName TEXT NOT NULL CHECK(length(trim(FirstName)) > 0),
                LastName TEXT NOT NULL CHECK(length(trim(LastName)) > 0),
                Phone TEXT NOT NULL,
                Email TEXT NOT NULL,
                TypeDetail TEXT NOT NULL
            );";
        command.ExecuteNonQuery();

        // Seed only a newly created table. Deleted contacts stay deleted after restarting.
        if (isNew)
        {
            Contact[] samples =
            {
                new BusinessContact("Maya", "Bennett", "757-555-0104",
                    "maya.bennett@example.com", "Harbor Design Studio"),
                new FamilyContact("Daniel", "Brooks", "757-555-0117",
                    "daniel.brooks@example.com", "Cousin"),
                new FriendContact("Jordan", "Rivera", "757-555-0128",
                    "jordan.rivera@example.com", "Running club")
            };
            foreach (Contact sample in samples)
            {
                command.CommandText = InsertSql;
                BindContact(command, sample);
                command.ExecuteNonQuery();
                command.Parameters.Clear();
            }
        }
        transaction.Commit();
    }

    private const string InsertSql = @"INSERT INTO Contacts
        (ContactType, FirstName, LastName, Phone, Email, TypeDetail)
        VALUES ($type, $first, $last, $phone, $email, $detail);";

    // Private helpers keep connection management and mapping inside this class.
    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public IEnumerable<Contact> GetAll()
    {
        return ReadContacts("SELECT * FROM Contacts ORDER BY LastName COLLATE NOCASE, FirstName COLLATE NOCASE, Id;");
    }

    public IEnumerable<Contact> FindByLastInitial(char initial)
    {
        // Match Week 3's case-insensitive behavior, including Unicode names.
        var matches = new List<Contact>();
        foreach (Contact contact in GetAll())
        {
            if (contact.LastName.StartsWith(initial.ToString(), StringComparison.OrdinalIgnoreCase))
                matches.Add(contact);
        }
        return matches;
    }

    public Contact? GetById(long id)
    {
        var matches = ReadContacts("SELECT * FROM Contacts WHERE Id=$id;", id);
        return matches.Count == 0 ? null : matches[0];
    }

    private List<Contact> ReadContacts(string sql, long? id = null)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        if (id.HasValue) command.Parameters.AddWithValue("$id", id.Value);
        using var reader = command.ExecuteReader();
        var contacts = new List<Contact>();
        while (reader.Read())
        {
            // Polymorphism: restore the correct derived object from its stored type.
            string first = reader.GetString(2);
            string last = reader.GetString(3);
            string phone = reader.GetString(4);
            string email = reader.GetString(5);
            string detail = reader.GetString(6);
            Contact contact = reader.GetString(1) switch
            {
                "Business" => new BusinessContact(first, last, phone, email, detail),
                "Family" => new FamilyContact(first, last, phone, email, detail),
                "Friend" => new FriendContact(first, last, phone, email, detail),
                _ => throw new InvalidOperationException("Unknown contact type in database.")
            };
            contact.Id = reader.GetInt64(0);
            contacts.Add(contact);
        }
        return contacts;
    }

    public long Add(Contact contact)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = InsertSql + " SELECT last_insert_rowid();";
        BindContact(command, contact);
        long id = Convert.ToInt64(command.ExecuteScalar());
        contact.Id = id;
        return id;
    }

    public bool Update(long id, Contact contact)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE Contacts SET ContactType=$type, FirstName=$first,
            LastName=$last, Phone=$phone, Email=$email, TypeDetail=$detail WHERE Id=$id;";
        BindContact(command, contact);
        command.Parameters.AddWithValue("$id", id);
        bool updated = command.ExecuteNonQuery() == 1;
        if (updated) contact.Id = id;
        return updated;
    }

    public bool Delete(long id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Contacts WHERE Id=$id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() == 1;
    }

    private static void BindContact(SqliteCommand command, Contact contact)
    {
        // Parameters store names containing apostrophes safely as data.
        string detail = contact switch
        {
            BusinessContact business => business.Company,
            FamilyContact family => family.Relationship,
            FriendContact friend => friend.HowWeMet,
            _ => throw new ArgumentException("Unsupported contact type.")
        };
        command.Parameters.AddWithValue("$type", contact.ContactType);
        command.Parameters.AddWithValue("$first", contact.FirstName);
        command.Parameters.AddWithValue("$last", contact.LastName);
        command.Parameters.AddWithValue("$phone", contact.Details.Phone);
        command.Parameters.AddWithValue("$email", contact.Details.Email);
        command.Parameters.AddWithValue("$detail", detail);
    }
}
