using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yomimono.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStandaloneComics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "BookId",
                table: "BookEditions",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "CoverUrl",
                table: "BookEditions",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "BookEditions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "BookEditions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "BookEditions",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDigital",
                table: "BookEditions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLiked",
                table: "BookEditions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PageCount",
                table: "BookEditions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PublicationYear",
                table: "BookEditions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Publisher",
                table: "BookEditions",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReadingStatus",
                table: "BookEditions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "BookEditions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "BookEditions",
                type: "uuid",
                nullable: true);

            // Edições já existentes passam a ter data de criação/atualização = data da migration.
            migrationBuilder.Sql("UPDATE \"BookEditions\" SET \"CreatedAt\" = now(), \"UpdatedAt\" = now();");

            migrationBuilder.CreateTable(
                name: "BookEditionAuthors",
                columns: table => new
                {
                    BookEditionId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookEditionAuthors", x => new { x.BookEditionId, x.AuthorId, x.Role });
                    table.ForeignKey(
                        name: "FK_BookEditionAuthors_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BookEditionAuthors_BookEditions_BookEditionId",
                        column: x => x.BookEditionId,
                        principalTable: "BookEditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookEditionGenres",
                columns: table => new
                {
                    BookEditionId = table.Column<Guid>(type: "uuid", nullable: false),
                    GenreId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookEditionGenres", x => new { x.BookEditionId, x.GenreId });
                    table.ForeignKey(
                        name: "FK_BookEditionGenres_BookEditions_BookEditionId",
                        column: x => x.BookEditionId,
                        principalTable: "BookEditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookEditionGenres_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookEditions_UserId",
                table: "BookEditions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookEditionAuthors_AuthorId",
                table: "BookEditionAuthors",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_BookEditionGenres_GenreId",
                table: "BookEditionGenres",
                column: "GenreId");

            migrationBuilder.AddForeignKey(
                name: "FK_BookEditions_AspNetUsers_UserId",
                table: "BookEditions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // HQs avulsas não existem no modelo anterior (BookId obrigatório).
            migrationBuilder.Sql("DELETE FROM \"BookEditions\" WHERE \"BookId\" IS NULL;");

            migrationBuilder.DropForeignKey(
                name: "FK_BookEditions_AspNetUsers_UserId",
                table: "BookEditions");

            migrationBuilder.DropTable(
                name: "BookEditionAuthors");

            migrationBuilder.DropTable(
                name: "BookEditionGenres");

            migrationBuilder.DropIndex(
                name: "IX_BookEditions_UserId",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "CoverUrl",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "IsDigital",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "IsLiked",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "PageCount",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "PublicationYear",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "Publisher",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "ReadingStatus",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "BookEditions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "BookEditions");

            migrationBuilder.AlterColumn<Guid>(
                name: "BookId",
                table: "BookEditions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
