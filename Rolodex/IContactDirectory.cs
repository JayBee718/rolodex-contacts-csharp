/*
 * Name: Jerald Bradley
 * Date: 12/05/2026
 * Assignment: SDC320 Project Week 4
 * Purpose: Defines the contact lookup operations used by the console menu.
 */

using System.Collections.Generic;

// Interface: any contact directory must provide both lookup operations.
public interface IContactDirectory
{
    IEnumerable<Contact> GetAll();
    IEnumerable<Contact> FindByLastInitial(char initial);
}
