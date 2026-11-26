using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class articlerateinit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ArticleID",
                table: "ArticleRatingTbl",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_ArticleRatingTbl_ArticleID",
                table: "ArticleRatingTbl",
                column: "ArticleID");

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleRatingTbl_ArticleTbl_ArticleID",
                table: "ArticleRatingTbl",
                column: "ArticleID",
                principalTable: "ArticleTbl",
                principalColumn: "ArticleID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArticleRatingTbl_ArticleTbl_ArticleID",
                table: "ArticleRatingTbl");

            migrationBuilder.DropIndex(
                name: "IX_ArticleRatingTbl_ArticleID",
                table: "ArticleRatingTbl");

            migrationBuilder.DropColumn(
                name: "ArticleID",
                table: "ArticleRatingTbl");
        }
    }
}
