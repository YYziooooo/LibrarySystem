using System;

class Program
{
    static void Main(string[] args)
    {
        var library = new LibraryManager();
        library.AddItem(new Novel(1, "The Great Gatsby", "F. Scott Fitzgerald"));
        library.AddItem(new Magazine(2, "National Geographic", 2025));
        library.AddItem(new TextBook(3, "C# Programming", "Pearson"));

        var alice = new Member("Alice");
        var bob = new Member("Bob");
        library.RegisterMember(alice);
        library.RegisterMember(bob);

        library.ShowCatalog();

        // Alice 借书
        var item = library.FindItemById(1);
        if (item != null) Console.WriteLine(alice.BorrowItem(item));
        item = library.FindItemById(2);
        if (item != null) Console.WriteLine(alice.BorrowItem(item));
        item = library.FindItemById(3);
        if (item != null) Console.WriteLine(alice.BorrowItem(item));

        // Alice 尝试借第4本
        item = new Novel(4, "To Kill a Mockingbird", "Harper Lee");
        library.AddItem(item);
        Console.WriteLine(alice.BorrowItem(item));
    }
}