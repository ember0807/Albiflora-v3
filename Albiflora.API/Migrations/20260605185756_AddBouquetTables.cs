using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Albiflora.API.Migrations
{
    /// <inheritdoc />
    public partial class AddBouquetTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bouquets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ShopId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PhotoUrl = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bouquets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BouquetItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BouquetId = table.Column<int>(type: "integer", nullable: false),
                    InventoryItemId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BouquetItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BouquetItems_Bouquets_BouquetId",
                        column: x => x.BouquetId,
                        principalTable: "Bouquets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BouquetItems_Inventory_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "Inventory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6781), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6782) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6791), new DateTime(2026, 6, 11, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6792) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6794), new DateTime(2026, 6, 11, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6795) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6797), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6797) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6800), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6800) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6803), new DateTime(2026, 6, 12, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6803) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6805), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6805) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6807), new DateTime(2026, 6, 11, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6808) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6810), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6810) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6813), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6813) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6815), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6815) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6817), new DateTime(2026, 6, 10, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6817) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6819), new DateTime(2026, 6, 12, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6820) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6821), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6822) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6824), new DateTime(2026, 6, 10, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6824) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6826), new DateTime(2026, 6, 11, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6826) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6828), new DateTime(2026, 6, 13, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6828) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6830), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6831) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6833), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6833) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6835), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6835) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6837), new DateTime(2026, 6, 11, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6837) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6839), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6839) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6841), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6842) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6844), new DateTime(2026, 6, 13, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6844) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6846), new DateTime(2026, 6, 12, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6846) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6848), new DateTime(2026, 6, 10, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6848) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6850), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6850) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6852), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6852) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6854), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6854) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6856), new DateTime(2026, 6, 12, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6857) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6858), new DateTime(2026, 6, 13, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6859) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6861), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6861) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6863), new DateTime(2026, 6, 12, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6863) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6866), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6866) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6868), new DateTime(2026, 6, 10, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6868) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6870), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6870) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6872), new DateTime(2026, 6, 10, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6873) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6874), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6875) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6876), new DateTime(2026, 6, 13, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6877) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6879), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6879) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6902), new DateTime(2026, 6, 11, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6902) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6904), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6905) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6907), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6907) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6909), new DateTime(2026, 6, 11, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6909) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6911), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6911) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6914), new DateTime(2026, 6, 13, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6914) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6916), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6916) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6918), new DateTime(2026, 6, 8, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6918) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6920), new DateTime(2026, 6, 13, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6921) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6923), new DateTime(2026, 6, 9, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6923) });

            migrationBuilder.UpdateData(
                table: "Shops",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6243), new DateTime(2027, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6244) });

            migrationBuilder.UpdateData(
                table: "Shops",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6259), new DateTime(2026, 6, 19, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6260) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubscriptionEndDate",
                value: new DateTime(2027, 6, 5, 18, 57, 55, 933, DateTimeKind.Utc).AddTicks(6365));

            migrationBuilder.CreateIndex(
                name: "IX_BouquetItems_BouquetId",
                table: "BouquetItems",
                column: "BouquetId");

            migrationBuilder.CreateIndex(
                name: "IX_BouquetItems_InventoryItemId",
                table: "BouquetItems",
                column: "InventoryItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BouquetItems");

            migrationBuilder.DropTable(
                name: "Bouquets");

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3822), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3823) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3835), new DateTime(2026, 6, 11, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3835) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3838), new DateTime(2026, 6, 11, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3839) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3842), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3842) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3844), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3844) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3847), new DateTime(2026, 6, 12, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3848) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3850), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3850) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3852), new DateTime(2026, 6, 11, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3852) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3854), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3855) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3857), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3858) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3859), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3860) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3862), new DateTime(2026, 6, 10, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3862) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3864), new DateTime(2026, 6, 12, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3864) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3866), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3866) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3868), new DateTime(2026, 6, 10, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3868) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3870), new DateTime(2026, 6, 11, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3870) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3872), new DateTime(2026, 6, 13, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3873) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3911), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3911) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3914), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3914) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3916), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3917) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3919), new DateTime(2026, 6, 11, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3919) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3921), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3921) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3924), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3924) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3926), new DateTime(2026, 6, 13, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3927) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3928), new DateTime(2026, 6, 12, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3929) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3931), new DateTime(2026, 6, 10, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3931) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3933), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3933) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3935), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3935) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3937), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3938) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3939), new DateTime(2026, 6, 12, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3940) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3942), new DateTime(2026, 6, 13, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3942) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3944), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3944) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3946), new DateTime(2026, 6, 12, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3946) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3949), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3949) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3951), new DateTime(2026, 6, 10, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3951) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3953), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3954) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3955), new DateTime(2026, 6, 10, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3956) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3958), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3958) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3960), new DateTime(2026, 6, 13, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3960) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3962), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3962) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3964), new DateTime(2026, 6, 11, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3965) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3966), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3967) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3969), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3969) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3971), new DateTime(2026, 6, 11, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3971) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3973), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3973) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3975), new DateTime(2026, 6, 13, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3975) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3977), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3977) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3979), new DateTime(2026, 6, 8, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3980) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3982), new DateTime(2026, 6, 13, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3982) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3984), new DateTime(2026, 6, 9, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3985) });

            migrationBuilder.UpdateData(
                table: "Shops",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3336), new DateTime(2027, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3337) });

            migrationBuilder.UpdateData(
                table: "Shops",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3351), new DateTime(2026, 6, 19, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3352) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubscriptionEndDate",
                value: new DateTime(2027, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3409));
        }
    }
}
