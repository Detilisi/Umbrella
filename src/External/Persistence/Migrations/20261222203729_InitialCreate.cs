using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Umbrella.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222203729_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Contacts",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                EmailAddress = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Contacts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Emails",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SenderAddress = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false),
                SenderName = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false),
                RecipientAddress = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false),
                Subject = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Body = table.Column<string>(type: "TEXT", maxLength: 50000, nullable: false),
                SentAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Emails", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                EmailAddress = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false),
                ProtectedPassword = table.Column<string>(type: "TEXT", nullable: false),
                DisplayName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Emails_SentAtUtc",
            table: "Emails",
            column: "SentAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Emails_Subject_SentAtUtc",
            table: "Emails",
            columns: new[] { "Subject", "SentAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_Users_EmailAddress",
            table: "Users",
            column: "EmailAddress",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Contacts");

        migrationBuilder.DropTable(
            name: "Emails");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
