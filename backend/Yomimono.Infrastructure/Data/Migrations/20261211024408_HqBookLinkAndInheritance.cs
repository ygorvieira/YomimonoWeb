using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yomimono.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class HqBookLinkAndInheritance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsLiked",
                table: "BookEditions",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDigital",
                table: "BookEditions",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            // Edições de encadernado existentes continuam herdando curtida e digital do livro (nulo = herda).
            migrationBuilder.Sql("UPDATE \"BookEditions\" SET \"IsLiked\" = NULL, \"IsDigital\" = NULL WHERE \"BookId\" IS NOT NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE \"BookEditions\" SET \"IsLiked\" = COALESCE(\"IsLiked\", false), \"IsDigital\" = COALESCE(\"IsDigital\", false);");

            migrationBuilder.AlterColumn<bool>(
                name: "IsLiked",
                table: "BookEditions",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDigital",
                table: "BookEditions",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);
        }
    }
}
