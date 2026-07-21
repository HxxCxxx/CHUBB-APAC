using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CHUBBbackend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    policyNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    policyholderName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    lineOfBusiness = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    premiumAmount = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    effectiveDate = table.Column<DateOnly>(type: "date", nullable: false),
                    expiryDate = table.Column<DateOnly>(type: "date", nullable: false),
                    region = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    underwriter = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    flaggedForReview = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    createdAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    updatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false, defaultValueSql: "(sysutcdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Policies", x => x.id);
                    table.CheckConstraint("CK_Policies_currency", "[currency] IN (N'USD', N'SGD', N'HKD', N'AUD', N'JPY', N'THB')");
                    table.CheckConstraint("CK_Policies_expiryDate_After_effectiveDate", "[expiryDate] > [effectiveDate]");
                    table.CheckConstraint("CK_Policies_lineOfBusiness", "[lineOfBusiness] IN (N'Property', N'Casualty', N'A&H', N'Marine')");
                    table.CheckConstraint("CK_Policies_policyNumber_Format", "[policyNumber] LIKE 'POL-[0-9][0-9][0-9][0-9][0-9][0-9]'");
                    table.CheckConstraint("CK_Policies_premiumAmount_Range", "[premiumAmount] BETWEEN 1000 AND 5000000");
                    table.CheckConstraint("CK_Policies_region", "[region] IN (N'Singapore', N'Hong Kong', N'Australia', N'Japan', N'Thailand', N'Indonesia', N'Malaysia', N'Philippines')");
                    table.CheckConstraint("CK_Policies_status", "[status] IN (N'Active', N'Expired', N'Pending', N'Cancelled')");
                });

            migrationBuilder.CreateIndex(
                name: "UQ_Policies_policyNumber",
                table: "Policies",
                column: "policyNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Policies");
        }
    }
}
