using System;
using System.Collections.Generic;
public class Video
{
    private string _title, _author;
    private int _length;
    private List<Comment> _comments = new List<Comment>();
    public Video(string title, string author, int length) { _title = title; _author = author; _length = length; }
    public void AddComment(Comment comment) { _comments.Add(comment); }
    public int GetCommentCount() { return _comments.Count; }
    public void DisplayVideoInfo()
    {
        Console.WriteLine($"Title: {_title}\nAuthor: {_author}\nLength: {_length} seconds");
        Console.WriteLine($"Number of comments: {GetCommentCount()}\nComments:");
        foreach (Comment comment in _comments) { Console.WriteLine(comment.GetCommentInfo()); }
        Console.WriteLine();
    }
}
