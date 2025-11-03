namespace webapi202520clase10b.Works.Domain.Model.Entities;

public class Blog
{
    public int BlogId { get; set; }
    public string Url { get; set; }
    
    public List<Post> Posts { get; set; }
}