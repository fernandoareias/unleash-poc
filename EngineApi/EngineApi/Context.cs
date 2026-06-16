public sealed class Context
{
    public required string CustomerId { get; init; }
    public decimal OrderTotal { get; set; }
    public decimal Discount { get; set; }
}
