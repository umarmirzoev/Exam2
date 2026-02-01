using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payment");
        builder.HasKey(pa => pa.Id);
        builder.Property(pa => pa.Status).HasConversion<string>();
        builder.Property(pa => pa.Provider).HasMaxLength(100);
        builder.HasOne(pa => pa.User).WithMany(pa => pa.Payments).HasForeignKey(pa => pa.UserId);
    }
}
