using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TournamentOrganizer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NullableFollowableIdFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Followable_FollowableId",
                table: "Teams");

            migrationBuilder.AlterColumn<string>(
                name: "FollowableId",
                table: "Teams",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Followable_FollowableId",
                table: "Teams",
                column: "FollowableId",
                principalTable: "Followable",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Followable_FollowableId",
                table: "Teams");

            migrationBuilder.AlterColumn<string>(
                name: "FollowableId",
                table: "Teams",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Followable_FollowableId",
                table: "Teams",
                column: "FollowableId",
                principalTable: "Followable",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
