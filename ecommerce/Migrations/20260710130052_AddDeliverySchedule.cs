using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ecommerce.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliverySchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeliveryTimeSlotId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DeliveryTimeSlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryTimeSlots", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BlockedDeliverySlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliveryTimeSlotId = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlockedDeliverySlots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BlockedDeliverySlots_DeliveryTimeSlots_DeliveryTimeSlotId",
                        column: x => x.DeliveryTimeSlotId,
                        principalTable: "DeliveryTimeSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DeliveryTimeSlotId",
                table: "Orders",
                column: "DeliveryTimeSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_BlockedDeliverySlots_Date_DeliveryTimeSlotId",
                table: "BlockedDeliverySlots",
                columns: new[] { "Date", "DeliveryTimeSlotId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BlockedDeliverySlots_DeliveryTimeSlotId",
                table: "BlockedDeliverySlots",
                column: "DeliveryTimeSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryTimeSlots_SortOrder",
                table: "DeliveryTimeSlots",
                column: "SortOrder");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_DeliveryTimeSlots_DeliveryTimeSlotId",
                table: "Orders",
                column: "DeliveryTimeSlotId",
                principalTable: "DeliveryTimeSlots",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_DeliveryTimeSlots_DeliveryTimeSlotId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "BlockedDeliverySlots");

            migrationBuilder.DropTable(
                name: "DeliveryTimeSlots");

            migrationBuilder.DropIndex(
                name: "IX_Orders_DeliveryTimeSlotId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DeliveryTimeSlotId",
                table: "Orders");
        }
    }
}
