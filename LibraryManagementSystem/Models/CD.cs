using System;

public class CD : LibraryItem
{
    public string Artist { get; private set; }

    public CD(int id, string title, string artist)
        : base(id, title)
    {
        Artist = artist;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"CD ID: {id }, Title: {Title}, Artist: {Artist}, Borrowed: {IsBorrowed}");
    }
}
