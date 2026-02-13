using System;

public class Comment
{
    public string BookName { get; set; }
    public string Author { get; set; }
    public string Category { get; set; }

    public string Text { get; set; }        // yorum
    public int Rating { get; set; }

    public string Username { get; set; }    // yorumu yapan
    public bool IsFavorite { get; set; }

    public DateTime Date { get; set; }
}






