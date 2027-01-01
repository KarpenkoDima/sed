using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sed.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFileInfoToDocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "document",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OriginalFileName",
                table: "document",
                type: "character varying(260)",
                maxLength: 260,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "SizeBytes",
                table: "document",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "StorageKey",
                table: "document",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "document");

            migrationBuilder.DropColumn(
                name: "OriginalFileName",
                table: "document");

            migrationBuilder.DropColumn(
                name: "SizeBytes",
                table: "document");

            migrationBuilder.DropColumn(
                name: "StorageKey",
                table: "document");
        }
    }
}
