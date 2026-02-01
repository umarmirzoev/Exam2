public class Course : BaseEntity
{
    public string Title {get;set;}= null!;
    public string? Description {get;set;}
    public decimal Price {get;set;}
    public Boolean IsPublished {get;set;}
    
    public List<CourseAccess> CourseAccesses { get; set; } = new();
}