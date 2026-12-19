using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoalBean.DAL.Migrations;

/// <inheritdoc />
public partial class _20261219230140_AddAmountReceived : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "AmountReceived",
            table: "Payments",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: false,
            defaultValue: 0m);
        migrationBuilder.Sql("""
            UPDATE [Payments]
            SET [AmountReceived] = [Amount];
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AmountReceived",
            table: "Payments");
    }
}
