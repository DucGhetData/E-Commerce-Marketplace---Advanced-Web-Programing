using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce_Marketplace.Migrations
{
    /// <inheritdoc />
    public partial class FixKeyLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    category_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    category_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.category_id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    user_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    username = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "Cart",
                columns: table => new
                {
                    cart_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    user_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    create_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    update_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cart", x => x.cart_id);
                    table.ForeignKey(
                        name: "FK_Cart_User_user_id",
                        column: x => x.user_id,
                        principalTable: "User",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Shops",
                columns: table => new
                {
                    shop_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    owner_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    shop_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    shop_rating = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: true),
                    create_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shops", x => x.shop_id);
                    table.ForeignKey(
                        name: "FK_Shops_User_owner_id",
                        column: x => x.owner_id,
                        principalTable: "User",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "User_Address",
                columns: table => new
                {
                    address_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    user_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    address_line1 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    city = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    state = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    postal_code = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    country = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    is_default = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User_Address", x => x.address_id);
                    table.ForeignKey(
                        name: "FK_User_Address_User_user_id",
                        column: x => x.user_id,
                        principalTable: "User",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    product_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: false),
                    shop_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    product_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    product_image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    create_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.product_id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_category_id",
                        column: x => x.category_id,
                        principalTable: "Categories",
                        principalColumn: "category_id");
                    table.ForeignKey(
                        name: "FK_Products_Shops_shop_id",
                        column: x => x.shop_id,
                        principalTable: "Shops",
                        principalColumn: "shop_id");
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    order_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    user_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    order_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    total_amount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    shiping_address_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.order_id);
                    table.ForeignKey(
                        name: "FK_Orders_User_Address_shiping_address_id",
                        column: x => x.shiping_address_id,
                        principalTable: "User_Address",
                        principalColumn: "address_id");
                    table.ForeignKey(
                        name: "FK_Orders_User_user_id",
                        column: x => x.user_id,
                        principalTable: "User",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "Product_Variants",
                columns: table => new
                {
                    variant_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    product_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    sku = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    stock_quantity = table.Column<int>(type: "int", nullable: false),
                    attributes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product_Variants", x => x.variant_id);
                    table.ForeignKey(
                        name: "FK_Product_Variants_Products_product_id",
                        column: x => x.product_id,
                        principalTable: "Products",
                        principalColumn: "product_id");
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    payment_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    order_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    payment_method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    amount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    payment_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.payment_id);
                    table.ForeignKey(
                        name: "FK_Payments_Orders_order_id",
                        column: x => x.order_id,
                        principalTable: "Orders",
                        principalColumn: "order_id");
                });

            migrationBuilder.CreateTable(
                name: "Shop_Orders",
                columns: table => new
                {
                    shop_order_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    order_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    shop_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    subtotal_amount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shop_Orders", x => x.shop_order_id);
                    table.ForeignKey(
                        name: "FK_Shop_Orders_Orders_order_id",
                        column: x => x.order_id,
                        principalTable: "Orders",
                        principalColumn: "order_id");
                    table.ForeignKey(
                        name: "FK_Shop_Orders_Shops_shop_id",
                        column: x => x.shop_id,
                        principalTable: "Shops",
                        principalColumn: "shop_id");
                });

            migrationBuilder.CreateTable(
                name: "Cart_items",
                columns: table => new
                {
                    cart_item_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    cart_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    variant_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cart_items", x => x.cart_item_id);
                    table.ForeignKey(
                        name: "FK_Cart_items_Cart_cart_id",
                        column: x => x.cart_id,
                        principalTable: "Cart",
                        principalColumn: "cart_id");
                    table.ForeignKey(
                        name: "FK_Cart_items_Product_Variants_variant_id",
                        column: x => x.variant_id,
                        principalTable: "Product_Variants",
                        principalColumn: "variant_id");
                });

            migrationBuilder.CreateTable(
                name: "Order_Items",
                columns: table => new
                {
                    order_item_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    shop_order_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    variant_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    price_at_purchase = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    OrderId = table.Column<string>(type: "nvarchar(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order_Items", x => x.order_item_id);
                    table.ForeignKey(
                        name: "FK_Order_Items_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "order_id");
                    table.ForeignKey(
                        name: "FK_Order_Items_Product_Variants_variant_id",
                        column: x => x.variant_id,
                        principalTable: "Product_Variants",
                        principalColumn: "variant_id");
                    table.ForeignKey(
                        name: "FK_Order_Items_Shop_Orders_shop_order_id",
                        column: x => x.shop_order_id,
                        principalTable: "Shop_Orders",
                        principalColumn: "shop_order_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cart_user_id",
                table: "Cart",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cart_items_cart_id",
                table: "Cart_items",
                column: "cart_id");

            migrationBuilder.CreateIndex(
                name: "IX_Cart_items_variant_id",
                table: "Cart_items",
                column: "variant_id");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Items_OrderId",
                table: "Order_Items",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Items_shop_order_id",
                table: "Order_Items",
                column: "shop_order_id");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Items_variant_id",
                table: "Order_Items",
                column: "variant_id");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_shiping_address_id",
                table: "Orders",
                column: "shiping_address_id");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_user_id",
                table: "Orders",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_order_id",
                table: "Payments",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Variants_product_id",
                table: "Product_Variants",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Variants_sku",
                table: "Product_Variants",
                column: "sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_category_id",
                table: "Products",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_shop_id",
                table: "Products",
                column: "shop_id");

            migrationBuilder.CreateIndex(
                name: "IX_Shop_Orders_order_id",
                table: "Shop_Orders",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_Shop_Orders_shop_id",
                table: "Shop_Orders",
                column: "shop_id");

            migrationBuilder.CreateIndex(
                name: "IX_Shops_owner_id",
                table: "Shops",
                column: "owner_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shops_shop_name",
                table: "Shops",
                column: "shop_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_email",
                table: "User",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_phone_number",
                table: "User",
                column: "phone_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_username",
                table: "User",
                column: "username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_Address_user_id",
                table: "User_Address",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cart_items");

            migrationBuilder.DropTable(
                name: "Order_Items");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Cart");

            migrationBuilder.DropTable(
                name: "Product_Variants");

            migrationBuilder.DropTable(
                name: "Shop_Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Shops");

            migrationBuilder.DropTable(
                name: "User_Address");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
