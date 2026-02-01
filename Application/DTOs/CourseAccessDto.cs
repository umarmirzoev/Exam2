public class CourseAccessInsertDto
{
    public int UserId { get; set; }
    public int CourseId { get; set; }
}

public class CourseAccessUpdateDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
    public DateTime? RevokedAt { get; set; }
}

public class CourseAccessGetDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public DateTime GrantedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public bool IsActive { get; set; }
}
