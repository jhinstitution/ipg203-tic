using System;

public class Magazine : LibraryItem
{
    public string IssueNumber { get; private set; }

    public Magazine(int id, string title, string issueNumber)
        : base(id, title)
    {
        IssueNumber = issueNumber;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Magazine ID: {ID}, Title: {Title}, Issue: {IssueNumber}, Borrowed: {IsBorrowed}");
    }
}