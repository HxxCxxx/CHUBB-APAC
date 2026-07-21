using CHUBBbackend.Domain;
using Microsoft.EntityFrameworkCore;

namespace CHUBBbackend.Infrastructure.Persistence;

public partial class ChubbApacContext : DbContext
{
    public ChubbApacContext()
    {
    }

    public ChubbApacContext(DbContextOptions<ChubbApacContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Policy> Policies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Policy>(entity =>
        {
            entity.HasIndex(e => e.PolicyNumber, "UQ_Policies_policyNumber").IsUnique();

            // These mirror the CHECK constraints in "CHUBB Table create scipt.sql".
            // They weren't captured when the context was scaffolded from the existing
            // database, so a migration generated from the model alone would silently
            // drop this integrity logic. Keeping the migration as the source of truth
            // means these need to live in the model too.
            entity.ToTable("Policies", tb =>
            {
                tb.HasCheckConstraint("CK_Policies_currency",
                    "[currency] IN (N'USD', N'SGD', N'HKD', N'AUD', N'JPY', N'THB')");
                tb.HasCheckConstraint("CK_Policies_expiryDate_After_effectiveDate",
                    "[expiryDate] > [effectiveDate]");
                tb.HasCheckConstraint("CK_Policies_lineOfBusiness",
                    "[lineOfBusiness] IN (N'Property', N'Casualty', N'A&H', N'Marine')");
                tb.HasCheckConstraint("CK_Policies_policyNumber_Format",
                    "[policyNumber] LIKE 'POL-[0-9][0-9][0-9][0-9][0-9][0-9]'");
                tb.HasCheckConstraint("CK_Policies_premiumAmount_Range",
                    "[premiumAmount] BETWEEN 1000 AND 5000000");
                tb.HasCheckConstraint("CK_Policies_region",
                    "[region] IN (N'Singapore', N'Hong Kong', N'Australia', N'Japan', N'Thailand', N'Indonesia', N'Malaysia', N'Philippines')");
                tb.HasCheckConstraint("CK_Policies_status",
                    "[status] IN (N'Active', N'Expired', N'Pending', N'Cancelled')");
            });

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())", "DF_Policies_id")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Policies_createdAt")
                .HasColumnName("createdAt");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasColumnName("currency");
            entity.Property(e => e.EffectiveDate).HasColumnName("effectiveDate");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiryDate");
            entity.Property(e => e.FlaggedForReview).HasColumnName("flaggedForReview");
            entity.Property(e => e.LineOfBusiness)
                .HasConversion(
                    v => v == Policy.LineOfBusinessChoices.AccidentAndHealth ? "A&H" : v.ToString(),
                    v => v == "A&H" ? Policy.LineOfBusinessChoices.AccidentAndHealth : Enum.Parse<Policy.LineOfBusinessChoices>(v))
                .HasMaxLength(20)
                .HasColumnName("lineOfBusiness");
            entity.Property(e => e.PolicyNumber)
                .HasMaxLength(20)
                .HasColumnName("policyNumber");
            entity.Property(e => e.PolicyholderName)
                .HasMaxLength(200)
                .HasColumnName("policyholderName");
            entity.Property(e => e.PremiumAmount)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("premiumAmount");
            entity.Property(e => e.Region)
                .HasMaxLength(50)
                .HasColumnName("region");
            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnName("status");
            entity.Property(e => e.Underwriter)
                .HasMaxLength(200)
                .HasColumnName("underwriter");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Policies_updatedAt")
                .HasColumnName("updatedAt");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
