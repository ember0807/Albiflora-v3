using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Albiflora.API.Migrations
{
    /// <inheritdoc />
    public partial class AddRichSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4876), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4877) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4887), new DateTime(2026, 6, 10, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4887) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4890), new DateTime(2026, 6, 10, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4890) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4893), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4894) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4896), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4896) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4930), new DateTime(2026, 6, 11, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4930) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4932), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4933) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4935), new DateTime(2026, 6, 10, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4935) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4937), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4938) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4940), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4941) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4942), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4943) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4945), new DateTime(2026, 6, 9, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4945) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4947), new DateTime(2026, 6, 11, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4948) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4950), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4950) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4952), new DateTime(2026, 6, 9, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4952) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4954), new DateTime(2026, 6, 10, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4955) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4956), new DateTime(2026, 6, 12, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4957) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4959), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4960) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4962), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4962) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4964), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4964) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4966), new DateTime(2026, 6, 10, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4967) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4969), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4969) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4971), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4971) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4973), new DateTime(2026, 6, 12, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4974) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4976), new DateTime(2026, 6, 11, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4976) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4978), new DateTime(2026, 6, 9, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4978) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4980), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4980) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4982), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4982) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4984), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4985) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4986), new DateTime(2026, 6, 11, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4987) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4989), new DateTime(2026, 6, 12, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4989) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4991), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4991) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4993), new DateTime(2026, 6, 11, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4994) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4995), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4996) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4998), new DateTime(2026, 6, 9, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4998) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5000), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5000) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5002), new DateTime(2026, 6, 9, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5003) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5004), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5005) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5007), new DateTime(2026, 6, 12, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5007) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5009), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5009) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5011), new DateTime(2026, 6, 10, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5011) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5013), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5014) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5016), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5016) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5018), new DateTime(2026, 6, 10, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5018) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5020), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5020) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5022), new DateTime(2026, 6, 12, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5022) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5024), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5025) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 3, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5027), new DateTime(2026, 6, 7, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5027) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5029), new DateTime(2026, 6, 12, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5029) });

            migrationBuilder.UpdateData(
                table: "Inventory",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "ArrivalDate", "ExpiryDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5031), new DateTime(2026, 6, 8, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(5032) });

            migrationBuilder.UpdateData(
                table: "Shops",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4432), new DateTime(2027, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4434) });

            migrationBuilder.UpdateData(
                table: "Shops",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "SubscriptionEndDate" },
                values: new object[] { new DateTime(2026, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4474), new DateTime(2026, 6, 18, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4476) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubscriptionEndDate",
                value: new DateTime(2027, 6, 4, 9, 37, 33, 73, DateTimeKind.Utc).AddTicks(4531));
        }
    }
}
