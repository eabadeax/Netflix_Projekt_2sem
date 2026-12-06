using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Netflix_Projekt_2sem.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SeriesId",
                table: "Tag",
                type: "int",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "SeriesId",
                table: "Season",
                type: "int",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "SeasonId",
                table: "Episode",
                type: "int",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_Tag_SeriesId",
                table: "Tag",
                column: "SeriesId");

            migrationBuilder.CreateIndex(
                name: "IX_Season_SeriesId",
                table: "Season",
                column: "SeriesId");

            migrationBuilder.CreateIndex(
                name: "IX_Episode_SeasonId",
                table: "Episode",
                column: "SeasonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Episode_Season_SeasonId",
                table: "Episode",
                column: "SeasonId",
                principalTable: "Season",
                principalColumn: "SeasonId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Season_Series_SeriesId",
                table: "Season",
                column: "SeriesId",
                principalTable: "Series",
                principalColumn: "SeriesId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tag_Series_SeriesId",
                table: "Tag",
                column: "SeriesId",
                principalTable: "Series",
                principalColumn: "SeriesId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Episode_Season_SeasonId",
                table: "Episode");

            migrationBuilder.DropForeignKey(
                name: "FK_Season_Series_SeriesId",
                table: "Season");

            migrationBuilder.DropForeignKey(
                name: "FK_Tag_Series_SeriesId",
                table: "Tag");

            migrationBuilder.DropIndex(
                name: "IX_Tag_SeriesId",
                table: "Tag");

            migrationBuilder.DropIndex(
                name: "IX_Season_SeriesId",
                table: "Season");

            migrationBuilder.DropIndex(
                name: "IX_Episode_SeasonId",
                table: "Episode");

            migrationBuilder.DropColumn(
                name: "SeriesId",
                table: "Tag");

            migrationBuilder.DropColumn(
                name: "SeriesId",
                table: "Season");

            migrationBuilder.DropColumn(
                name: "SeasonId",
                table: "Episode");
        }
    }
}
