using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoalBean.DAL.Migrations;

/// <inheritdoc />
public partial class _20261219224058_AddOrderItemNameSnapshot : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ProductNameSnapshot",
            table: "OrderItems",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");
        migrationBuilder.Sql("""
            UPDATE [Payments]
            SET [AmountReceived] = [Amount];
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ProductNameSnapshot",
            table: "OrderItems");
    }
}
