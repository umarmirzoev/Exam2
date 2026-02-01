public class User : BaseEntity
{
    public string Fullname {get;set;} = null!;
    public string Email {get;set;} = null!;

    public List<Subscription> Subscriptions { get; set; } = new();
    public List<Payment> Payments { get; set; } = new();
    public List<CourseAccess> CourseAccesses { get; set; } = new();
    
}
