using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "network_contours",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_network_contours", x => x.id);
                    table.CheckConstraint("ck_network_contours_code", "code ~ '^[A-Z][A-Z0-9_-]{1,31}$'");
                    table.CheckConstraint("ck_network_contours_name_length", "char_length(btrim(name)) BETWEEN 1 AND 120");
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    login = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    full_name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.CheckConstraint("ck_users_full_name_length", "char_length(btrim(full_name)) BETWEEN 1 AND 120");
                    table.CheckConstraint("ck_users_login", "login ~ '^[a-z0-9][a-z0-9._-]{2,63}$'");
                    table.CheckConstraint("ck_users_role", "role IN ('Employee', 'SecurityAdmin', 'SecurityHead')");
                });

            migrationBuilder.CreateTable(
                name: "access_requests",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    request_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    purpose = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    contour_id = table.Column<long>(type: "bigint", nullable: false),
                    justification = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false, defaultValue: "New"),
                    created_by_user_id = table.Column<long>(type: "bigint", nullable: false),
                    assignee_user_id = table.Column<long>(type: "bigint", nullable: true),
                    cancel_reason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_access_requests", x => x.id);
                    table.CheckConstraint("ck_access_requests_cancel_reason", "status <> 'Cancelled' OR (cancel_reason IS NOT NULL AND char_length(btrim(cancel_reason)) BETWEEN 5 AND 300)");
                    table.CheckConstraint("ck_access_requests_dates", "updated_at >= created_at");
                    table.CheckConstraint("ck_access_requests_justification_length", "char_length(btrim(justification)) BETWEEN 10 AND 500");
                    table.CheckConstraint("ck_access_requests_number_format", "request_number ~ '^VPN-[0-9]{4}-[0-9]{3}$'");
                    table.CheckConstraint("ck_access_requests_purpose_length", "char_length(btrim(purpose)) BETWEEN 5 AND 80");
                    table.CheckConstraint("ck_access_requests_status", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                    table.ForeignKey(
                        name: "fk_access_requests_assignee",
                        column: x => x.assignee_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_access_requests_author",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_access_requests_contour",
                        column: x => x.contour_id,
                        principalTable: "network_contours",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "network_contours",
                columns: new[] { "id", "code", "description", "is_active", "name" },
                values: new object[,]
                {
                    { 1L, "CORP", "Основные информационные системы и файловые ресурсы компании.", true, "Корпоративный контур" },
                    { 2L, "DMZ", "Публичные сервисы, доступные из внешней сети.", true, "Демилитаризованная зона" },
                    { 3L, "OT", "АСУ ТП и оборудование производственного участка.", true, "Технологический контур" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "created_at", "full_name", "is_active", "login", "password_hash", "role" },
                values: new object[,]
                {
                    { 1L, new DateTimeOffset(new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 3, 0, 0, 0)), "Петров Иван Сергеевич", true, "i.petrov", "$2b$12$DEMO_HASH_EMPLOYEE_000000000000000000000000000000000000", "Employee" },
                    { 2L, new DateTimeOffset(new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 3, 0, 0, 0)), "Смирнова Анна Павловна", true, "a.smirnova", "$2b$12$DEMO_HASH_ADMIN_ONE_00000000000000000000000000000000000", "SecurityAdmin" },
                    { 3L, new DateTimeOffset(new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 3, 0, 0, 0)), "Орлов Дмитрий Викторович", true, "d.orlov", "$2b$12$DEMO_HASH_ADMIN_TWO_00000000000000000000000000000000000", "SecurityAdmin" },
                    { 4L, new DateTimeOffset(new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 3, 0, 0, 0)), "Волкова Елена Михайловна", true, "e.volkova", "$2b$12$DEMO_HASH_HEAD_0000000000000000000000000000000000000000", "SecurityHead" },
                    { 5L, new DateTimeOffset(new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 3, 0, 0, 0)), "Козлов Максим Андреевич", true, "m.kozlov", "$2b$12$DEMO_HASH_ADMIN_THREE_0000000000000000000000000000000000", "SecurityAdmin" },
                    { 6L, new DateTimeOffset(new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 3, 0, 0, 0)), "Иванова Светлана Олеговна", true, "s.ivanova", "$2b$12$DEMO_HASH_EMPLOYEE_TWO_0000000000000000000000000000000000", "Employee" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_access_requests_assignee",
                table: "access_requests",
                column: "assignee_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_access_requests_contour",
                table: "access_requests",
                column: "contour_id");

            migrationBuilder.CreateIndex(
                name: "ix_access_requests_created_at",
                table: "access_requests",
                column: "created_at",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "ix_access_requests_created_by",
                table: "access_requests",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_access_requests_status",
                table: "access_requests",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ux_access_requests_number",
                table: "access_requests",
                column: "request_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_network_contours_code",
                table: "network_contours",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_users_login",
                table: "users",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "access_requests");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "network_contours");
        }
    }
}
