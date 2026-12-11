/*
 * Name: Jerald Bradley
 * Date: 12/10/2026
 * Assignment: SDC320 Final Project
 * Purpose: Defines persistent CRUD operations in addition to contact lookup.
 */

// Abstraction: the console uses this contract independently of SQLite commands.
public interface IContactRepository : IContactDirectory
{
    Contact? GetById(long id);
    long Add(Contact contact);
    bool Update(long id, Contact contact);
    bool Delete(long id);
}
