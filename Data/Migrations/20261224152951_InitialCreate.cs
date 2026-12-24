using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebCatalog.Data.Migrations;

/// <inheritdoc />
public partial class _20261224152951_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "display_technologies",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_display_technologies", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "manufacturers",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_manufacturers", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "operating_systems",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_operating_systems", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "resolutions",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                width = table.Column<int>(type: "integer", nullable: false),
                height = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_resolutions", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "televisions",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                manufacturer_id = table.Column<long>(type: "bigint", nullable: false),
                technology_id = table.Column<long>(type: "bigint", nullable: false),
                resolution_id = table.Column<long>(type: "bigint", nullable: false),
                os_id = table.Column<long>(type: "bigint", nullable: false),
                model = table.Column<string>(type: "text", nullable: false),
                diagonal = table.Column<decimal>(type: "numeric", nullable: false),
                price = table.Column<decimal>(type: "numeric", nullable: false),
                production_year = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_televisions", x => x.id);
                table.ForeignKey(
                    name: "FK_televisions_display_technologies_technology_id",
                    column: x => x.technology_id,
                    principalTable: "display_technologies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_televisions_manufacturers_manufacturer_id",
                    column: x => x.manufacturer_id,
                    principalTable: "manufacturers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_televisions_operating_systems_os_id",
                    column: x => x.os_id,
                    principalTable: "operating_systems",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_televisions_resolutions_resolution_id",
                    column: x => x.resolution_id,
                    principalTable: "resolutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_televisions_manufacturer_id",
            table: "televisions",
            column: "manufacturer_id");

        migrationBuilder.CreateIndex(
            name: "IX_televisions_os_id",
            table: "televisions",
            column: "os_id");

        migrationBuilder.CreateIndex(
            name: "IX_televisions_resolution_id",
            table: "televisions",
            column: "resolution_id");

        migrationBuilder.CreateIndex(
            name: "IX_televisions_technology_id",
            table: "televisions",
            column: "technology_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "televisions");

        migrationBuilder.DropTable(
            name: "display_technologies");

        migrationBuilder.DropTable(
            name: "manufacturers");

        migrationBuilder.DropTable(
            name: "operating_systems");

        migrationBuilder.DropTable(
            name: "resolutions");
    }
}
