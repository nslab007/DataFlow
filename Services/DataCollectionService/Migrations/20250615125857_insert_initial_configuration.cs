using DataCollectionService.Entities;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataCollectionService.Migrations
{
    /// <inheritdoc />
    public partial class insert_initial_configuration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                "IngestionConfigurations",
                columns: [
                    nameof(IngestionConfigurationEntity.Id),
                     nameof(IngestionConfigurationEntity.Tickers),
                     nameof(IngestionConfigurationEntity.Enabled),
                     nameof(IngestionConfigurationEntity.Function)],
                values: [
                    1, 
                    "AAPL",
                    true, 
                    "NEW_SENTIMENT"]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData("IngestionConfiguration", nameof(IngestionConfigurationEntity.Id), 1);
        }
    }
}
