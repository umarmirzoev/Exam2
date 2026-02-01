using System.Data.Common;

public class Payment : BaseEntity
{

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int SubscriptionId { get; set; }
    public Subscription Subscription { get; set; } = null!;
    public decimal Amount {get;set;}
    public int PaidAt {get;set;}
    public string  Status {get;set;} = null!;
    public string? Provider {get;set;}
    public string? ExternamReference {get;set;}
}