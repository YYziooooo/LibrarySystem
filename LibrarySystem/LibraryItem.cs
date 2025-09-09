using System;

public abstract class LibraryItem
{
    private readonly int id;
    private readonly string title;
    public ItemType ItemType { get; }
    public int Id => id;
    public string Title => title;
    public LibraryItem(int id, string title, ItemType itemType)
    {
        this.id = id;
        this.title = title;
        this.ItemType = itemType;
    }
    public abstract string GetDetails();
}
