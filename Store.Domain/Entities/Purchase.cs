namespace Store.Domain.Entities;

public class Purchase
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int AppId { get; set; }
    public decimal PricePaid { get; set; }
    public DateTime PurchasedAt { get; set; }
    public bool IsRefunded { get; set; }
}
