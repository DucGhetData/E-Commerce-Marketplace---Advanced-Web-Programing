using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce_Marketplace.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOrderItemRelationFromOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_Items_Orders_OrderId",
                table: "Order_Items");

            migrationBuilder.DropIndex(
                name: "IX_Order_Items_OrderId",
                table: "Order_Items");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Order_Items");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OrderId",
                table: "Order_Items",
                type: "nvarchar(36)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Order_Items_OrderId",
                table: "Order_Items",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Items_Orders_OrderId",
                table: "Order_Items",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "order_id");
        }
    }
}
