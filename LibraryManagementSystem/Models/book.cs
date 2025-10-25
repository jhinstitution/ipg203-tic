using System;

public class Book : LibraryItem
{
    public string Author { get; private set; }

    public Book(int id, string title, string author)
        : base(id, title)
    {
        Author = author;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Book ID: {Book id}, Title: {Title}, Author: {writer}, Borrowed: {IsBorrowed}");
    }
}
