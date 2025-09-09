using System;
using System.Collections.Generic;

public class LibraryManager
{
    private List<LibraryItem> catalog = new List<LibraryItem>();
    private List<Member> members = new List<Member>();
    public void AddItem(LibraryItem item)
    {
        catalog.Add(item);
    }
    public void RegisterMember(Member member)
    {
        members.Add(member);
    }
    public void ShowCatalog()
    {
        Console.WriteLine("Library Catalog:");
        foreach (var item in catalog)
        {
            Console.WriteLine(item.GetDetails());
        }
    }
    public LibraryItem? FindItemById(int id) => catalog.Find(i => i.Id == id);
    public Member? FindMemberByName(string name) => members.Find(m => m.Name == name);
}
