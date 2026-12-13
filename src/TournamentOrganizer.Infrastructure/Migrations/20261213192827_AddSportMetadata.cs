using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TournamentOrganizer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSportMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "Sports",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "AddedByUserId",
                table: "Sports",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AddedOn",
                table: "Sports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Sports_AddedByUserId",
                table: "Sports",
                column: "AddedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sports_AspNetUsers_AddedByUserId",
                table: "Sports",
                column: "AddedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sports_AspNetUsers_AddedByUserId",
                table: "Sports");

            migrationBuilder.DropIndex(
                name: "IX_Sports_AddedByUserId",
                table: "Sports");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "Sports");

            migrationBuilder.DropColumn(
                name: "AddedByUserId",
                table: "Sports");

            migrationBuilder.DropColumn(
                name: "AddedOn",
                table: "Sports");
        }
    }
}
