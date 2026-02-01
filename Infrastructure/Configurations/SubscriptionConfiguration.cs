using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("Subscription");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.StartDate).IsRequired();
        builder.Property(s => s.EndDate).IsRequired();
        builder.Property(s => s.CreateAt).HasDefaultValueSql("NOW()");
        builder.HasOne(s => s.User).WithMany(s => s.Subscriptions).HasForeignKey(s => s.UserId);
        builder.HasOne(s => s.Plan).WithMany(s => s.Subscriptions).HasForeignKey(s => s.PlanId);
    }
}
