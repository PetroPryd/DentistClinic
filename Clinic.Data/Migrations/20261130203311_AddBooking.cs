using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Clinic.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:btree_gist", ",,");

            migrationBuilder.CreateTable(
                name: "bookings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    contact_patient_id = table.Column<int>(type: "integer", nullable: false),
                    booked_by_user_id = table.Column<int>(type: "integer", nullable: true),
                    mode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    source = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    verification_token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    verification_expires_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bookings", x => x.id);
                    table.ForeignKey(
                        name: "fk_bookings_patients_contact_patient_id",
                        column: x => x.contact_patient_id,
                        principalTable: "patients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bookings_users_booked_by_user_id",
                        column: x => x.booked_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "appointments",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    booking_id = table.Column<int>(type: "integer", nullable: false),
                    patient_id = table.Column<int>(type: "integer", nullable: false),
                    dentist_id = table.Column<int>(type: "integer", nullable: false),
                    starts_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ends_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    total_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    patient_note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    cancelled_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cancelled_by_user_id = table.Column<int>(type: "integer", nullable: true),
                    cancellation_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_appointments", x => x.id);
                    table.CheckConstraint("ck_appointments_price", "total_price >= 0");
                    table.CheckConstraint("ck_appointments_range", "ends_at > starts_at");
                    table.ForeignKey(
                        name: "fk_appointments_bookings_booking_id",
                        column: x => x.booking_id,
                        principalTable: "bookings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_appointments_dentists_dentist_id",
                        column: x => x.dentist_id,
                        principalTable: "dentists",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_appointments_patients_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_appointments_users_cancelled_by_user_id",
                        column: x => x.cancelled_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "appointment_procedures",
                columns: table => new
                {
                    appointment_id = table.Column<int>(type: "integer", nullable: false),
                    procedure_id = table.Column<int>(type: "integer", nullable: false),
                    price_at_booking = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    duration_at_booking = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_appointment_procedures", x => new { x.appointment_id, x.procedure_id });
                    table.CheckConstraint("ck_appointment_procedures_values", "price_at_booking >= 0 AND duration_at_booking > 0");
                    table.ForeignKey(
                        name: "fk_appointment_procedures_appointments_appointment_id",
                        column: x => x.appointment_id,
                        principalTable: "appointments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_appointment_procedures_procedures_procedure_id",
                        column: x => x.procedure_id,
                        principalTable: "procedures",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_appointment_procedures_procedure_id",
                table: "appointment_procedures",
                column: "procedure_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_booking_id",
                table: "appointments",
                column: "booking_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_cancelled_by_user_id",
                table: "appointments",
                column: "cancelled_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_dentist_id_starts_at",
                table: "appointments",
                columns: new[] { "dentist_id", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ix_appointments_patient_id_starts_at",
                table: "appointments",
                columns: new[] { "patient_id", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ix_appointments_status_starts_at",
                table: "appointments",
                columns: new[] { "status", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ix_bookings_booked_by_user_id",
                table: "bookings",
                column: "booked_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_bookings_contact_patient_id",
                table: "bookings",
                column: "contact_patient_id");

            migrationBuilder.CreateIndex(
                name: "ix_bookings_status_verification_expires_at",
                table: "bookings",
                columns: new[] { "status", "verification_expires_at" });

            migrationBuilder.CreateIndex(
                name: "ix_bookings_verification_token_hash",
                table: "bookings",
                column: "verification_token_hash",
                unique: true);
            // Overlap protection, enforced by the database itself.
            // EF can't generate exclusion constraints, so they're written here by hand.
            //
            // EXCLUDE USING gist (...): no two rows may match on ALL of these at once:
            //   dentist_id WITH =                        -> same dentist
            //   tsrange(starts_at, ends_at) WITH &&      -> time ranges overlap
            // WHERE (status <> 'Cancelled'): cancelled appointments don't count, so they free the slot.
            // tsrange includes the start and excludes the end: 10:00-10:30 and 10:30-11:00 don't overlap.
            migrationBuilder.Sql("""
                ALTER TABLE appointments ADD CONSTRAINT ex_appointments_dentist_overlap
                    EXCLUDE USING gist (dentist_id WITH =, tsrange(starts_at, ends_at) WITH &&)
                    WHERE (status <> 'Cancelled');

                ALTER TABLE appointments ADD CONSTRAINT ex_appointments_patient_overlap
                    EXCLUDE USING gist (patient_id WITH =, tsrange(starts_at, ends_at) WITH &&)
                    WHERE (status <> 'Cancelled');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "appointment_procedures");

            migrationBuilder.DropTable(
                name: "appointments");

            migrationBuilder.DropTable(
                name: "bookings");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:btree_gist", ",,");
        }
    }
}
