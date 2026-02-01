 
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CourseAccessConfiguration : IEntityTypeConfiguration<CourseAccess>
{
    public void Configure(EntityTypeBuilder<CourseAccess> builder)
    {
        builder.ToTable("CourseAccess");
        builder.HasKey(ca => ca.Id);
        builder.Property(ca => ca.IsActive).HasDefaultValueSql("true");
        builder.HasOne(ca => ca.User).WithMany(ca => ca.CourseAccesses).HasForeignKey(x => x.UserId);
        builder.HasOne(ca => ca.Course).WithMany(ca => ca.CourseAccesses).HasForeignKey(ca => ca.CourseId);
    }
}