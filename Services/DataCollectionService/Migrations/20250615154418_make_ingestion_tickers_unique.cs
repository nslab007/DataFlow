using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataCollectionService.Migrations
{
    /// <inheritdoc />
    public partial class make_ingestion_tickers_unique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IngestionConfiguration_Tickers",
                table: "IngestionConfigurations");

            migrationBuilder.CreateIndex(
                name: "IX_IngestionConfiguration_Tickers",
                table: "IngestionConfigurations",
                column: "Tickers",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IngestionConfiguration_Tickers",
                table: "IngestionConfigurations");

            migrationBuilder.CreateIndex(
                name: "IX_IngestionConfiguration_Tickers",
                table: "IngestionConfigurations",
                column: "Tickers");
        }
    }
}
