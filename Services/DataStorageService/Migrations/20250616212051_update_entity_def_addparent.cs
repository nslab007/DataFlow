using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataStorageService.Migrations
{
    /// <inheritdoc />
    public partial class update_entity_def_addparent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Feeds_AlphaVantageNewSentimentResults_AlphaVantageNewSentim~",
                table: "Feeds");

            migrationBuilder.DropIndex(
                name: "IX_Feeds_AlphaVantageNewSentimentResultEntityId",
                table: "Feeds");

            migrationBuilder.DropColumn(
                name: "AlphaVantageNewSentimentResultEntityId",
                table: "Feeds");

            migrationBuilder.AddColumn<long>(
                name: "NewSentimentResultEntityId",
                table: "Feeds",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Feeds_NewSentimentResultEntityId",
                table: "Feeds",
                column: "NewSentimentResultEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Feeds_AlphaVantageNewSentimentResults_NewSentimentResultEnt~",
                table: "Feeds",
                column: "NewSentimentResultEntityId",
                principalTable: "AlphaVantageNewSentimentResults",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Feeds_AlphaVantageNewSentimentResults_NewSentimentResultEnt~",
                table: "Feeds");

            migrationBuilder.DropIndex(
                name: "IX_Feeds_NewSentimentResultEntityId",
                table: "Feeds");

            migrationBuilder.DropColumn(
                name: "NewSentimentResultEntityId",
                table: "Feeds");

            migrationBuilder.AddColumn<long>(
                name: "AlphaVantageNewSentimentResultEntityId",
                table: "Feeds",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Feeds_AlphaVantageNewSentimentResultEntityId",
                table: "Feeds",
                column: "AlphaVantageNewSentimentResultEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Feeds_AlphaVantageNewSentimentResults_AlphaVantageNewSentim~",
                table: "Feeds",
                column: "AlphaVantageNewSentimentResultEntityId",
                principalTable: "AlphaVantageNewSentimentResults",
                principalColumn: "Id");
        }
    }
}
