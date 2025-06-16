using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataStorageService.Migrations
{
    /// <inheritdoc />
    public partial class add_tickers_in_models_defs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tickers",
                table: "AlphaVantageNewSentimentResults",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tickers",
                table: "AlphaVantageNewSentimentResults");
        }
    }
}
