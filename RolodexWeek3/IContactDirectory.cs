/*
 * Name: Jerald Bradley
 * Date: 11/28/2026
 * Assignment: SDC320 Project Week 3
 * Purpose: IContactDirectory interface defines the contact lookup operations used by the console menu.
 */

using System.Collections.Generic;

// Interface: any contact directory must provide both lookup operations.
public interface IContactDirectory
{
    IEnumerable<Contact> GetAll();
    IEnumerable<Contact> FindByLastInitial(char initial);
}
