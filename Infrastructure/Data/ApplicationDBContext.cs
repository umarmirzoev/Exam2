using Npgsql;
using Microsoft.EntityFrameworkCore;
public class ApplicationDBContext(DbContextOptions<ApplicationDBContext> options): DbContext(options)
{
    public DbSet<Course> Courses => Set<Course> ();
    public DbSet<CourseAccess> CourseAccesses => Set<CourseAccess> ();
    public DbSet<User> Users => Set<User> ();
    public DbSet<Plan> Plans => Set<Plan> ();
    public DbSet<Payment> Payments => Set<Payment> ();
    public DbSet<Subscription> Subscriptions => Set<Subscription> ();

}