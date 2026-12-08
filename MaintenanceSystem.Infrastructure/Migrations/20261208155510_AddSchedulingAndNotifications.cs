using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaintenanceSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSchedulingAndNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_TECHNICIAN_ACCOUNT_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropColumn(
                name: "TICKET_NUMBER",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.AddColumn<int>(
                name: "REASON_ID",
                table: "MNTSYS_MNT_RESCHEDULE",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "START_MONTH",
                table: "MNTSYS_MNT_EQUIPMENT",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "COMPLETED_BY_ACCOUNT_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CRITICALITY",
                table: "MNTSYS_MNT_ACTIVITY",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ESTIMATED_DURATION_MINUTES",
                table: "MNTSYS_MNT_ACTIVITY",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NOT_PERFORMED_REASON_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PROCEDURE_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "WORKING_DAYS_MASK",
                table: "MNTSYS_CAT_SITE",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)31);

            migrationBuilder.CreateTable(
                name: "MNTSYS_CAT_REASON",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TYPE = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CREATED_BY = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UPDATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATED_BY = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_CAT_REASON", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_CAT_TECHNICIAN_PROFILE",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ACCOUNT_ID = table.Column<int>(type: "int", nullable: false),
                    WEEKLY_CAPACITY_MINUTES = table.Column<int>(type: "int", nullable: true),
                    DEFAULT_PLANT_ID = table.Column<int>(type: "int", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CREATED_BY = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UPDATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATED_BY = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_CAT_TECHNICIAN_PROFILE", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MNTSYS_CAT_TECHNICIAN_PROFILE_MNTSYS_CAT_PLANT_DEFAULT_PLANT_ID",
                        column: x => x.DEFAULT_PLANT_ID,
                        principalTable: "MNTSYS_CAT_PLANT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MNTSYS_CAT_TECHNICIAN_PROFILE_MNTSYS_IDM_ACCOUNT_ACCOUNT_ID",
                        column: x => x.ACCOUNT_ID,
                        principalTable: "MNTSYS_IDM_ACCOUNT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_CFG_NOTIFICATION_RULE",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SITE_ID = table.Column<int>(type: "int", nullable: true),
                    EVENT = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DAYS_OFFSET = table.Column<int>(type: "int", nullable: true),
                    REPEAT_DAILY = table.Column<bool>(type: "bit", nullable: false),
                    NOTIFY_ASSIGNEE = table.Column<bool>(type: "bit", nullable: false),
                    EXTRA_EMAILS = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MIN_CRITICALITY = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CREATED_BY = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UPDATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATED_BY = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_CFG_NOTIFICATION_RULE", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MNTSYS_CFG_NOTIFICATION_RULE_MNTSYS_CAT_SITE_SITE_ID",
                        column: x => x.SITE_ID,
                        principalTable: "MNTSYS_CAT_SITE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_IDM_ACCOUNT_SITE",
                columns: table => new
                {
                    ACCOUNT_ID = table.Column<int>(type: "int", nullable: false),
                    SITE_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_IDM_ACCOUNT_SITE", x => new { x.ACCOUNT_ID, x.SITE_ID });
                    table.ForeignKey(
                        name: "FK_MNTSYS_IDM_ACCOUNT_SITE_MNTSYS_CAT_SITE_SITE_ID",
                        column: x => x.SITE_ID,
                        principalTable: "MNTSYS_CAT_SITE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MNTSYS_IDM_ACCOUNT_SITE_MNTSYS_IDM_ACCOUNT_ACCOUNT_ID",
                        column: x => x.ACCOUNT_ID,
                        principalTable: "MNTSYS_IDM_ACCOUNT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_NTF_NOTIFICATION_LOG",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MAINTENANCE_ACTIVITY_ID = table.Column<int>(type: "int", nullable: false),
                    NOTIFICATION_RULE_ID = table.Column<int>(type: "int", nullable: true),
                    EVENT = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SEND_DAY = table.Column<DateOnly>(type: "date", nullable: false),
                    RECIPIENTS = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SENT_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    STATUS = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ERROR_MESSAGE = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_NTF_NOTIFICATION_LOG", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MNTSYS_NTF_NOTIFICATION_LOG_MNTSYS_CFG_NOTIFICATION_RULE_NOTIFICATION_RULE_ID",
                        column: x => x.NOTIFICATION_RULE_ID,
                        principalTable: "MNTSYS_CFG_NOTIFICATION_RULE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MNTSYS_NTF_NOTIFICATION_LOG_MNTSYS_MNT_ACTIVITY_MAINTENANCE_ACTIVITY_ID",
                        column: x => x.MAINTENANCE_ACTIVITY_ID,
                        principalTable: "MNTSYS_MNT_ACTIVITY",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "MNTSYS_CAT_REASON",
                columns: new[] { "ID", "CODE", "CREATED_BY", "CREATED_DATE", "DESCRIPTION", "IS_ACTIVE", "TYPE", "UPDATED_BY", "UPDATED_DATE" },
                values: new object[,]
                {
                    { 1, "NO_ACCESS", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Falta de acceso al equipo", true, "NotPerformed", null, null },
                    { 2, "SPARE_PART", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Falta de refacción", true, "NotPerformed", null, null },
                    { 3, "PRODUCTION", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Producción no liberó el equipo", true, "NotPerformed", null, null },
                    { 4, "TECH_UNAVAILABLE", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Técnico no disponible", true, "NotPerformed", null, null },
                    { 5, "PLANT_SHUTDOWN", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cierre de planta", true, "NotPerformed", null, null },
                    { 6, "OTHER", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Otro", true, "NotPerformed", null, null },
                    { 7, "PRODUCTION", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Solicitud de producción", true, "Reschedule", null, null },
                    { 8, "TECH_UNAVAILABLE", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Técnico no disponible", true, "Reschedule", null, null },
                    { 9, "PLANT_SHUTDOWN", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cierre de planta", true, "Reschedule", null, null },
                    { 10, "OVERLAP", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Empalme con otra actividad", true, "Reschedule", null, null },
                    { 11, "OTHER", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Otro", true, "Reschedule", null, null },
                    { 12, "EQUIPMENT_RETIRED", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Equipo dado de baja o reemplazado", true, "Cancel", null, null },
                    { 13, "DUPLICATED", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Actividad duplicada", true, "Cancel", null, null },
                    { 14, "OTHER", "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Otro", true, "Cancel", null, null }
                });

            migrationBuilder.InsertData(
                table: "MNTSYS_CFG_NOTIFICATION_RULE",
                columns: new[] { "ID", "CREATED_BY", "CREATED_DATE", "DAYS_OFFSET", "EVENT", "EXTRA_EMAILS", "IS_ACTIVE", "MIN_CRITICALITY", "NOTIFY_ASSIGNEE", "REPEAT_DAILY", "SITE_ID", "UPDATED_BY", "UPDATED_DATE" },
                values: new object[,]
                {
                    { 1, "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), -7, "OneWeek", null, true, null, true, false, null, null, null },
                    { 2, "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), -2, "TwoDays", null, true, null, true, false, null, null, null },
                    { 3, "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "DueDay", null, true, null, true, false, null, null, null },
                    { 4, "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Overdue", null, true, null, true, true, null, null, null },
                    { 5, "SYSTEM", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Rescheduled", null, true, null, true, false, null, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_RESCHEDULE_REASON_ID",
                table: "MNTSYS_MNT_RESCHEDULE",
                column: "REASON_ID");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MNTSYS_MNT_EQUIPMENT_START_MONTH",
                table: "MNTSYS_MNT_EQUIPMENT",
                sql: "[START_MONTH] IS NULL OR [START_MONTH] BETWEEN 1 AND 12");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_COMPLETED_BY_ACCOUNT_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                column: "COMPLETED_BY_ACCOUNT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_NOT_PERFORMED_REASON_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                column: "NOT_PERFORMED_REASON_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_PROCEDURE_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                column: "PROCEDURE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_TECHNICIAN_ACCOUNT_ID_SCHEDULED_DATE",
                table: "MNTSYS_MNT_ACTIVITY",
                columns: new[] { "TECHNICIAN_ACCOUNT_ID", "SCHEDULED_DATE" });

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_CAT_NON_WORKING_DAY_SITE_ID_DATE",
                table: "MNTSYS_CAT_NON_WORKING_DAY",
                columns: new[] { "SITE_ID", "DATE" },
                unique: true,
                filter: "[PLANT_ID] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_CAT_REASON_TYPE_CODE",
                table: "MNTSYS_CAT_REASON",
                columns: new[] { "TYPE", "CODE" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_CAT_TECHNICIAN_PROFILE_ACCOUNT_ID",
                table: "MNTSYS_CAT_TECHNICIAN_PROFILE",
                column: "ACCOUNT_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_CAT_TECHNICIAN_PROFILE_DEFAULT_PLANT_ID",
                table: "MNTSYS_CAT_TECHNICIAN_PROFILE",
                column: "DEFAULT_PLANT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_CFG_NOTIFICATION_RULE_SITE_ID_EVENT",
                table: "MNTSYS_CFG_NOTIFICATION_RULE",
                columns: new[] { "SITE_ID", "EVENT" });

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_IDM_ACCOUNT_SITE_SITE_ID",
                table: "MNTSYS_IDM_ACCOUNT_SITE",
                column: "SITE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_NTF_NOTIFICATION_LOG_MAINTENANCE_ACTIVITY_ID_EVENT_SEND_DAY",
                table: "MNTSYS_NTF_NOTIFICATION_LOG",
                columns: new[] { "MAINTENANCE_ACTIVITY_ID", "EVENT", "SEND_DAY" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_NTF_NOTIFICATION_LOG_NOTIFICATION_RULE_ID",
                table: "MNTSYS_NTF_NOTIFICATION_LOG",
                column: "NOTIFICATION_RULE_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_MNTSYS_MNT_ACTIVITY_MNTSYS_CAT_PROCEDURE_PROCEDURE_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                column: "PROCEDURE_ID",
                principalTable: "MNTSYS_CAT_PROCEDURE",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MNTSYS_MNT_ACTIVITY_MNTSYS_CAT_REASON_NOT_PERFORMED_REASON_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                column: "NOT_PERFORMED_REASON_ID",
                principalTable: "MNTSYS_CAT_REASON",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MNTSYS_MNT_ACTIVITY_MNTSYS_IDM_ACCOUNT_COMPLETED_BY_ACCOUNT_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                column: "COMPLETED_BY_ACCOUNT_ID",
                principalTable: "MNTSYS_IDM_ACCOUNT",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MNTSYS_MNT_RESCHEDULE_MNTSYS_CAT_REASON_REASON_ID",
                table: "MNTSYS_MNT_RESCHEDULE",
                column: "REASON_ID",
                principalTable: "MNTSYS_CAT_REASON",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            // Criticality Low/Medium/High/Critical -> Level1..Level3 (Level3 = most critical).
            migrationBuilder.Sql(@"
UPDATE MNTSYS_MNT_EQUIPMENT
SET CRITICALITY = CASE CRITICALITY
    WHEN 'Low' THEN 'Level1'
    WHEN 'Medium' THEN 'Level2'
    WHEN 'High' THEN 'Level3'
    WHEN 'Critical' THEN 'Level3'
    ELSE CRITICALITY END;");

            // Snapshot existing activities from their equipment.
            migrationBuilder.Sql(@"
UPDATE a
SET a.CRITICALITY = e.CRITICALITY,
    a.PROCEDURE_ID = e.PROCEDURE_ID,
    a.ESTIMATED_DURATION_MINUTES = p.ESTIMATED_DURATION_MINUTES
FROM MNTSYS_MNT_ACTIVITY a
JOIN MNTSYS_MNT_EQUIPMENT e ON e.ID = a.EQUIPMENT_ID
LEFT JOIN MNTSYS_CAT_PROCEDURE p ON p.ID = e.PROCEDURE_ID;");

            // Final roles; existing roles are left untouched.
            migrationBuilder.Sql(@"
INSERT INTO MNTSYS_IDM_ROLE (ROLE_NAME, IS_ACTIVE)
SELECT r.ROLE_NAME, 1
FROM (VALUES (N'Administrador'), (N'Planeador'), (N'Ejecutor')) r(ROLE_NAME)
WHERE NOT EXISTS (SELECT 1 FROM MNTSYS_IDM_ROLE x WHERE x.ROLE_NAME = r.ROLE_NAME);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Critical cannot be distinguished from High after the Up conversion.
            migrationBuilder.Sql(@"
UPDATE MNTSYS_MNT_EQUIPMENT
SET CRITICALITY = CASE CRITICALITY
    WHEN 'Level1' THEN 'Low'
    WHEN 'Level2' THEN 'Medium'
    WHEN 'Level3' THEN 'High'
    ELSE CRITICALITY END;");
            migrationBuilder.DropForeignKey(
                name: "FK_MNTSYS_MNT_ACTIVITY_MNTSYS_CAT_PROCEDURE_PROCEDURE_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropForeignKey(
                name: "FK_MNTSYS_MNT_ACTIVITY_MNTSYS_CAT_REASON_NOT_PERFORMED_REASON_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropForeignKey(
                name: "FK_MNTSYS_MNT_ACTIVITY_MNTSYS_IDM_ACCOUNT_COMPLETED_BY_ACCOUNT_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropForeignKey(
                name: "FK_MNTSYS_MNT_RESCHEDULE_MNTSYS_CAT_REASON_REASON_ID",
                table: "MNTSYS_MNT_RESCHEDULE");

            migrationBuilder.DropTable(
                name: "MNTSYS_CAT_REASON");

            migrationBuilder.DropTable(
                name: "MNTSYS_CAT_TECHNICIAN_PROFILE");

            migrationBuilder.DropTable(
                name: "MNTSYS_IDM_ACCOUNT_SITE");

            migrationBuilder.DropTable(
                name: "MNTSYS_NTF_NOTIFICATION_LOG");

            migrationBuilder.DropTable(
                name: "MNTSYS_CFG_NOTIFICATION_RULE");

            migrationBuilder.DropIndex(
                name: "IX_MNTSYS_MNT_RESCHEDULE_REASON_ID",
                table: "MNTSYS_MNT_RESCHEDULE");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MNTSYS_MNT_EQUIPMENT_START_MONTH",
                table: "MNTSYS_MNT_EQUIPMENT");

            migrationBuilder.DropIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_COMPLETED_BY_ACCOUNT_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_NOT_PERFORMED_REASON_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_PROCEDURE_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_TECHNICIAN_ACCOUNT_ID_SCHEDULED_DATE",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropIndex(
                name: "IX_MNTSYS_CAT_NON_WORKING_DAY_SITE_ID_DATE",
                table: "MNTSYS_CAT_NON_WORKING_DAY");

            migrationBuilder.DropColumn(
                name: "REASON_ID",
                table: "MNTSYS_MNT_RESCHEDULE");

            migrationBuilder.DropColumn(
                name: "START_MONTH",
                table: "MNTSYS_MNT_EQUIPMENT");

            migrationBuilder.DropColumn(
                name: "COMPLETED_BY_ACCOUNT_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropColumn(
                name: "CRITICALITY",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropColumn(
                name: "ESTIMATED_DURATION_MINUTES",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropColumn(
                name: "NOT_PERFORMED_REASON_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropColumn(
                name: "PROCEDURE_ID",
                table: "MNTSYS_MNT_ACTIVITY");

            migrationBuilder.DropColumn(
                name: "WORKING_DAYS_MASK",
                table: "MNTSYS_CAT_SITE");

            migrationBuilder.AddColumn<string>(
                name: "TICKET_NUMBER",
                table: "MNTSYS_MNT_ACTIVITY",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_ACTIVITY_TECHNICIAN_ACCOUNT_ID",
                table: "MNTSYS_MNT_ACTIVITY",
                column: "TECHNICIAN_ACCOUNT_ID");
        }
    }
}
