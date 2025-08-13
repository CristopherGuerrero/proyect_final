using System;
using System.Collections.Generic;

namespace MyGram.Models;

public class Post
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string UserAvatar { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string Caption { get; set; } = "";
    public int Likes { get; set; }
    public DateTime Date { get; set; }
    public string Location { get; set; } = "";
    public List<Comment> Comments { get; set; } = new();
}
