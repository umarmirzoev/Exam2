public class PaymentInsertDto
{
    public int UserId { get; set; }
    public int SubscriptionId { get; set; }
    public decimal Amount { get; set; }
    public string Provider { get; set; } = null!;
}

public class PaymentUpdateDto
{
    public int Id { get; set; }
    public string Status { get; set; } = null!;
    public string ExternalReference { get; set; } = null!;
}

public class PaymentGetDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int SubscriptionId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
    public string Status { get; set; } = null!;
    public string Provider { get; set; } = null!;
    public string ExternalReference { get; set; } = null!;
}
