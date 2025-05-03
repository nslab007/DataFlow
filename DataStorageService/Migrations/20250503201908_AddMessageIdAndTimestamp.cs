using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataStorageService.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageIdAndTimestamp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MessageId",
                table: "AlphaVantageNewSentimentResults",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "Timestamp",
                table: "AlphaVantageNewSentimentResults",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MessageId",
                table: "AlphaVantageNewSentimentResults");

            migrationBuilder.DropColumn(
                name: "Timestamp",
                table: "AlphaVantageNewSentimentResults");
        }
    }
}
