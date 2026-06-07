using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Albiflora.API.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationshipOwnerToShop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Shops_ShopId",
                table: "Users");

            migrationBuilder.AddColumn<bool>(
                name: "IsAiEnabled",
                table: "Shops",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "Shops",
                type: "integer",
                nullable: true);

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
                columns: new[] { "CreatedAt", "IsAiEnabled", "OwnerId", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3336), false, null, new DateTime(2027, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3337) });

            migrationBuilder.UpdateData(
                table: "Shops",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "IsAiEnabled", "OwnerId", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3351), false, null, new DateTime(2026, 6, 19, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3352) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubscriptionEndDate",
                value: new DateTime(2027, 6, 5, 12, 29, 10, 772, DateTimeKind.Utc).AddTicks(3409));

            migrationBuilder.CreateIndex(
                name: "IX_Shops_OwnerId",
                table: "Shops",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shops_Users_OwnerId",
                table: "Shops",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Shops_ShopId",
                table: "Users",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shops_Users_OwnerId",
                table: "Shops");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Shops_ShopId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Shops_OwnerId",
                table: "Shops");

            migrationBuilder.DropColumn(
                name: "IsAiEnabled",
                table: "Shops");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Shops");

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4753), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4754) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4763), new DateTime(2026, 6, 10, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4763) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4766), new DateTime(2026, 6, 10, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4766) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4769), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4769) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4771), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4771) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4774), new DateTime(2026, 6, 11, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4774) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4776), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4776) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4778), new DateTime(2026, 6, 10, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4778) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4780), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4781) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4783), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4784) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4785), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4786) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4788), new DateTime(2026, 6, 9, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4788) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4790), new DateTime(2026, 6, 11, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4790) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4792), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4793) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4794), new DateTime(2026, 6, 9, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4795) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4797), new DateTime(2026, 6, 10, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4797) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4799), new DateTime(2026, 6, 12, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4799) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4814), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4815) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4817), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4817) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4819), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4820) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4821), new DateTime(2026, 6, 10, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4822) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4824), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4824) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4826), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4826) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4828), new DateTime(2026, 6, 12, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4828) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4830), new DateTime(2026, 6, 11, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4831) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4832), new DateTime(2026, 6, 9, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4833) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4834), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4835) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4837), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4837) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4839), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4839) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4841), new DateTime(2026, 6, 11, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4841) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4843), new DateTime(2026, 6, 12, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4844) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4846), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4846) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4848), new DateTime(2026, 6, 11, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4848) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4850), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4851) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4853), new DateTime(2026, 6, 9, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4853) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4855), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4855) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4857), new DateTime(2026, 6, 9, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4858) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4860), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4860) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4862), new DateTime(2026, 6, 12, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4862) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4864), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4864) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4866), new DateTime(2026, 6, 10, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4866) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4868), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4869) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4870), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4871) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4872), new DateTime(2026, 6, 10, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4873) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4875), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4875) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4877), new DateTime(2026, 6, 12, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4877) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4879), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4879) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4881), new DateTime(2026, 6, 7, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4881) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4883), new DateTime(2026, 6, 12, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4884) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4886), new DateTime(2026, 6, 8, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4886) });

            migrationBuilder.UpdateData(
                table: "Shops",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4323), new DateTime(2027, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4324) });

            migrationBuilder.UpdateData(
                table: "Shops",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4337), new DateTime(2026, 6, 18, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4337) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubscriptionEndDate",
                value: new DateTime(2027, 6, 4, 20, 58, 3, 471, DateTimeKind.Utc).AddTicks(4390));

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Shops_ShopId",
                table: "Users",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "Id");
        }
    }
}
