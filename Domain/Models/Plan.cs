using System.IO.Compression;

public class Plan :BaseEntity
{
    public string Name {get;set;} = null!;
    public decimal Price {get;set;}
    public DateTime DurationDays {get;set;}
    public Boolean IsActive {get;set;}
 
    public List<Subscription> Subscriptions { get; set; } = new();
}