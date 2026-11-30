using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Clinic.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dentists",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    title = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    photo_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    calendar_color = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    treats_children = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dentists", x => x.id);
                    table.ForeignKey(
                        name: "fk_dentists_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dentist_procedures",
                columns: table => new
                {
                    dentist_id = table.Column<int>(type: "integer", nullable: false),
                    procedure_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dentist_procedures", x => new { x.dentist_id, x.procedure_id });
                    table.ForeignKey(
                        name: "fk_dentist_procedures_dentists_dentist_id",
                        column: x => x.dentist_id,
                        principalTable: "dentists",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_dentist_procedures_procedures_procedure_id",
                        column: x => x.procedure_id,
                        principalTable: "procedures",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dentist_translations",
                columns: table => new
                {
                    language_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    dentist_id = table.Column<int>(type: "integer", nullable: false),
                    specialization = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    bio = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dentist_translations", x => new { x.dentist_id, x.language_code });
                    table.ForeignKey(
                        name: "fk_dentist_translations_dentists_dentist_id",
                        column: x => x.dentist_id,
                        principalTable: "dentists",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_dentist_translations_languages_language_code",
                        column: x => x.language_code,
                        principalTable: "languages",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "time_off",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dentist_id = table.Column<int>(type: "integer", nullable: false),
                    starts_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ends_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    reason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_time_off", x => x.id);
                    table.CheckConstraint("ck_time_off_range", "ends_at > starts_at");
                    table.ForeignKey(
                        name: "fk_time_off_dentists_dentist_id",
                        column: x => x.dentist_id,
                        principalTable: "dentists",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "working_hours",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dentist_id = table.Column<int>(type: "integer", nullable: false),
                    day_of_week = table.Column<int>(type: "integer", nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_working_hours", x => x.id);
                    table.CheckConstraint("ck_working_hours_range", "end_time > start_time");
                    table.ForeignKey(
                        name: "fk_working_hours_dentists_dentist_id",
                        column: x => x.dentist_id,
                        principalTable: "dentists",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_dentist_procedures_procedure_id",
                table: "dentist_procedures",
                column: "procedure_id");

            migrationBuilder.CreateIndex(
                name: "ix_dentist_translations_language_code",
                table: "dentist_translations",
                column: "language_code");

            migrationBuilder.CreateIndex(
                name: "ix_dentists_user_id",
                table: "dentists",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_time_off_dentist_id_starts_at",
                table: "time_off",
                columns: new[] { "dentist_id", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ix_working_hours_dentist_id_day_of_week",
                table: "working_hours",
                columns: new[] { "dentist_id", "day_of_week" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dentist_procedures");

            migrationBuilder.DropTable(
                name: "dentist_translations");

            migrationBuilder.DropTable(
                name: "time_off");

            migrationBuilder.DropTable(
                name: "working_hours");

            migrationBuilder.DropTable(
                name: "dentists");
        }
    }
}
