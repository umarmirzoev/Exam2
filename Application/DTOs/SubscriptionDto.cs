public class SubscriptionInsertDto
{
    public int UserId { get; set; }
    public int PlanId { get; set; }
}

public class SubscriptionUpdateDto
{
    public int Id { get; set; }
    public int PlanId { get; set; }
}

public class SubscriptionGetDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
