namespace Store.Domain.Entities;

public class App
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int DeveloperId { get; set; }
    public bool IsFeatured { get; set; }
    public decimal DiscountPercentage { get; set; }
    public DateTime PublishedAt { get; set; }
    public decimal AverageRating { get; set; }
    public int TotalReviews { get; set; }
}
