// LibraryItem.cs
using System;

public abstract class LibraryItem
{
    public int ID { get; private set; }
    public string Title { get; private set; }
    public bool IsBorrowed { get; protected set; }

    public LibraryItem(int id, string title)
    {
        ID = id;
        Title = title;
        IsBorrowed = false;
    }

    public virtual void Borrow()
    {
        if (IsBorrowed)
            Console.WriteLine($"{Title} is already borrowed.");
        else
        {
            IsBorrowed = true;
            Console.WriteLine($"{Title} has been borrowed.");
        }
    }

    public virtual void Return()
    {
        if (!IsBorrowed)
            Console.WriteLine($"{Title} was not borrowed.");
        else
        {
            IsBorrowed = false;
            Console.WriteLine($"{Title} has been returned.");
        }
    }

    public abstract void DisplayInfo();
}
