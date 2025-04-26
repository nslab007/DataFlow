using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DataStorageService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AlphaVantageNewSentimentResults",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Items = table.Column<int>(type: "integer", nullable: false),
                    SentimentScoreDefinition = table.Column<string>(type: "text", nullable: false),
                    RelevanceScoreDefinition = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlphaVantageNewSentimentResults", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Feeds",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    TimePublished = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Authors = table.Column<List<string>>(type: "text[]", nullable: false),
                    Summary = table.Column<string>(type: "text", nullable: false),
                    BannerImageUrl = table.Column<string>(type: "text", nullable: false),
                    Source = table.Column<string>(type: "text", nullable: false),
                    CategoryWithinSource = table.Column<string>(type: "text", nullable: false),
                    SourceDomain = table.Column<string>(type: "text", nullable: false),
                    OverallSentimentScore = table.Column<float>(type: "real", nullable: false),
                    OverallSentimentLabel = table.Column<string>(type: "text", nullable: false),
                    AlphaVantageNewSentimentResultEntityId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feeds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Feeds_AlphaVantageNewSentimentResults_AlphaVantageNewSentim~",
                        column: x => x.AlphaVantageNewSentimentResultEntityId,
                        principalTable: "AlphaVantageNewSentimentResults",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Feeds_AlphaVantageNewSentimentResultEntityId",
                table: "Feeds",
                column: "AlphaVantageNewSentimentResultEntityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Feeds");

            migrationBuilder.DropTable(
                name: "AlphaVantageNewSentimentResults");
        }
    }
}
