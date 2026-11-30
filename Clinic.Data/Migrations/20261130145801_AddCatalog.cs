using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Clinic.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "procedure_categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_procedure_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "procedure_category_translations",
                columns: table => new
                {
                    language_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    procedure_category_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_procedure_category_translations", x => new { x.procedure_category_id, x.language_code });
                    table.ForeignKey(
                        name: "fk_procedure_category_translations_languages_language_code",
                        column: x => x.language_code,
                        principalTable: "languages",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_procedure_category_translations_procedure_categories_proced",
                        column: x => x.procedure_category_id,
                        principalTable: "procedure_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "procedures",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    procedure_category_id = table.Column<int>(type: "integer", nullable: false),
                    price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    duration_minutes = table.Column<int>(type: "integer", nullable: false),
                    min_age = table.Column<int>(type: "integer", nullable: true),
                    max_age = table.Column<int>(type: "integer", nullable: true),
                    image_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_bookable_online = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_procedures", x => x.id);
                    table.CheckConstraint("ck_procedures_age", "min_age IS NULL OR max_age IS NULL OR min_age <= max_age");
                    table.CheckConstraint("ck_procedures_duration", "duration_minutes > 0");
                    table.CheckConstraint("ck_procedures_price", "price >= 0");
                    table.ForeignKey(
                        name: "fk_procedures_procedure_categories_procedure_category_id",
                        column: x => x.procedure_category_id,
                        principalTable: "procedure_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "procedure_conflicts",
                columns: table => new
                {
                    procedure_id = table.Column<int>(type: "integer", nullable: false),
                    conflicts_with_procedure_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_procedure_conflicts", x => new { x.procedure_id, x.conflicts_with_procedure_id });
                    table.CheckConstraint("ck_procedure_conflicts_order", "procedure_id < conflicts_with_procedure_id");
                    table.ForeignKey(
                        name: "fk_procedure_conflicts_procedures_conflicts_with_procedure_id",
                        column: x => x.conflicts_with_procedure_id,
                        principalTable: "procedures",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_procedure_conflicts_procedures_procedure_id",
                        column: x => x.procedure_id,
                        principalTable: "procedures",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "procedure_translations",
                columns: table => new
                {
                    language_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    procedure_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_procedure_translations", x => new { x.procedure_id, x.language_code });
                    table.ForeignKey(
                        name: "fk_procedure_translations_languages_language_code",
                        column: x => x.language_code,
                        principalTable: "languages",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_procedure_translations_procedures_procedure_id",
                        column: x => x.procedure_id,
                        principalTable: "procedures",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_procedure_category_translations_language_code",
                table: "procedure_category_translations",
                column: "language_code");

            migrationBuilder.CreateIndex(
                name: "ix_procedure_conflicts_conflicts_with_procedure_id",
                table: "procedure_conflicts",
                column: "conflicts_with_procedure_id");

            migrationBuilder.CreateIndex(
                name: "ix_procedure_translations_language_code",
                table: "procedure_translations",
                column: "language_code");

            migrationBuilder.CreateIndex(
                name: "ix_procedures_procedure_category_id_sort_order",
                table: "procedures",
                columns: new[] { "procedure_category_id", "sort_order" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "procedure_category_translations");

            migrationBuilder.DropTable(
                name: "procedure_conflicts");

            migrationBuilder.DropTable(
                name: "procedure_translations");

            migrationBuilder.DropTable(
                name: "procedures");

            migrationBuilder.DropTable(
                name: "procedure_categories");
        }
    }
}
