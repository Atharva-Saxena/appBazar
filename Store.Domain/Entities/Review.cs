namespace Store.Domain.Entities;

public class Review
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int AppId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
    public DateTime ReviewedAt { get; set; }
}
