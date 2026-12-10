using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaintenanceSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateV03 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MNTSYS_CAT_EQUIPMENT_TYPE",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DEFAULT_LEVEL = table.Column<int>(type: "int", nullable: false),
                    DEFAULT_FREQUENCY_MONTHS = table.Column<int>(type: "int", nullable: false),
                    INSTRUCTIONS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_CAT_EQUIPMENT_TYPE", x => x.ID);
                    table.CheckConstraint("CK_MNTSYS_CAT_EQUIPMENT_TYPE_DEFAULT_FREQUENCY_MONTHS", "[DEFAULT_FREQUENCY_MONTHS] IN (1,2,3,4,6,12)");
                    table.CheckConstraint("CK_MNTSYS_CAT_EQUIPMENT_TYPE_DEFAULT_LEVEL", "[DEFAULT_LEVEL] IN (1,2,3)");
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_CAT_PLANT",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CODE = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_CAT_PLANT", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_IDM_ACCOUNT",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DOMAIN_USER_NAME = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EMAIL = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    DISPLAY_NAME = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LAST_LOGIN_AT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_IDM_ACCOUNT", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_IDM_ROLE",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_IDM_ROLE", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_CAT_PLANT_CLOSURE",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PLANT_ID = table.Column<int>(type: "int", nullable: true),
                    TYPE = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    START_DATE = table.Column<DateOnly>(type: "date", nullable: false),
                    END_DATE = table.Column<DateOnly>(type: "date", nullable: false),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_CAT_PLANT_CLOSURE", x => x.ID);
                    table.CheckConstraint("CK_MNTSYS_CAT_PLANT_CLOSURE_DATES", "[END_DATE] >= [START_DATE]");
                    table.CheckConstraint("CK_MNTSYS_CAT_PLANT_CLOSURE_TYPE", "[TYPE] IN ('Cierre','Festivo')");
                    table.ForeignKey(
                        name: "FK_MNTSYS_CAT_PLANT_CLOSURE_MNTSYS_CAT_PLANT_PLANT_ID",
                        column: x => x.PLANT_ID,
                        principalTable: "MNTSYS_CAT_PLANT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_MNT_EQUIPMENT",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PLANT_ID = table.Column<int>(type: "int", nullable: false),
                    EQUIPMENT_TYPE_ID = table.Column<int>(type: "int", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LOCATION = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    LEVEL = table.Column<int>(type: "int", nullable: false),
                    FREQUENCY_MONTHS = table.Column<int>(type: "int", nullable: false),
                    LAST_DONE_DATE = table.Column<DateOnly>(type: "date", nullable: true),
                    NEXT_DUE_MONTH = table.Column<DateOnly>(type: "date", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_MNT_EQUIPMENT", x => x.ID);
                    table.CheckConstraint("CK_MNTSYS_MNT_EQUIPMENT_FREQUENCY_MONTHS", "[FREQUENCY_MONTHS] IN (1,2,3,4,6,12)");
                    table.CheckConstraint("CK_MNTSYS_MNT_EQUIPMENT_LEVEL", "[LEVEL] IN (1,2,3)");
                    table.CheckConstraint("CK_MNTSYS_MNT_EQUIPMENT_NEXT_DUE_MONTH", "DAY([NEXT_DUE_MONTH]) = 1");
                    table.ForeignKey(
                        name: "FK_MNTSYS_MNT_EQUIPMENT_MNTSYS_CAT_EQUIPMENT_TYPE_EQUIPMENT_TYPE_ID",
                        column: x => x.EQUIPMENT_TYPE_ID,
                        principalTable: "MNTSYS_CAT_EQUIPMENT_TYPE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MNTSYS_MNT_EQUIPMENT_MNTSYS_CAT_PLANT_PLANT_ID",
                        column: x => x.PLANT_ID,
                        principalTable: "MNTSYS_CAT_PLANT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_AUD_ACTIVITY_LOG",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ACCOUNT_ID = table.Column<int>(type: "int", nullable: true),
                    OCCURRED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ACTION = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ENTITY = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ENTITY_ID = table.Column<int>(type: "int", nullable: true),
                    DETAIL = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_AUD_ACTIVITY_LOG", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MNTSYS_AUD_ACTIVITY_LOG_MNTSYS_IDM_ACCOUNT_ACCOUNT_ID",
                        column: x => x.ACCOUNT_ID,
                        principalTable: "MNTSYS_IDM_ACCOUNT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_IDM_ACCOUNT_PLANT",
                columns: table => new
                {
                    ACCOUNT_ID = table.Column<int>(type: "int", nullable: false),
                    PLANT_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_IDM_ACCOUNT_PLANT", x => new { x.ACCOUNT_ID, x.PLANT_ID });
                    table.ForeignKey(
                        name: "FK_MNTSYS_IDM_ACCOUNT_PLANT_MNTSYS_CAT_PLANT_PLANT_ID",
                        column: x => x.PLANT_ID,
                        principalTable: "MNTSYS_CAT_PLANT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MNTSYS_IDM_ACCOUNT_PLANT_MNTSYS_IDM_ACCOUNT_ACCOUNT_ID",
                        column: x => x.ACCOUNT_ID,
                        principalTable: "MNTSYS_IDM_ACCOUNT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_IDM_ACCOUNT_ROLE",
                columns: table => new
                {
                    ACCOUNT_ID = table.Column<int>(type: "int", nullable: false),
                    ROLE_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_IDM_ACCOUNT_ROLE", x => new { x.ACCOUNT_ID, x.ROLE_ID });
                    table.ForeignKey(
                        name: "FK_MNTSYS_IDM_ACCOUNT_ROLE_MNTSYS_IDM_ACCOUNT_ACCOUNT_ID",
                        column: x => x.ACCOUNT_ID,
                        principalTable: "MNTSYS_IDM_ACCOUNT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MNTSYS_IDM_ACCOUNT_ROLE_MNTSYS_IDM_ROLE_ROLE_ID",
                        column: x => x.ROLE_ID,
                        principalTable: "MNTSYS_IDM_ROLE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MNTSYS_MNT_MAINTENANCE",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EQUIPMENT_ID = table.Column<int>(type: "int", nullable: false),
                    PERIOD_MONTH = table.Column<DateOnly>(type: "date", nullable: false),
                    PLANNED_DATE = table.Column<DateOnly>(type: "date", nullable: true),
                    ASSIGNED_ACCOUNT_ID = table.Column<int>(type: "int", nullable: false),
                    POINTS = table.Column<int>(type: "int", nullable: false),
                    STATUS = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    COMPLETED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    COMPLETED_BY_ACCOUNT_ID = table.Column<int>(type: "int", nullable: true),
                    COMMENT = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MNTSYS_MNT_MAINTENANCE", x => x.ID);
                    table.CheckConstraint("CK_MNTSYS_MNT_MAINTENANCE_PERIOD_MONTH", "DAY([PERIOD_MONTH]) = 1");
                    table.CheckConstraint("CK_MNTSYS_MNT_MAINTENANCE_POINTS", "[POINTS] IN (1,2,3)");
                    table.CheckConstraint("CK_MNTSYS_MNT_MAINTENANCE_STATUS", "[STATUS] IN ('Pendiente','Realizado','Atrasado','RealizadoConAtraso','NoRealizado')");
                    table.ForeignKey(
                        name: "FK_MNTSYS_MNT_MAINTENANCE_MNTSYS_IDM_ACCOUNT_ASSIGNED_ACCOUNT_ID",
                        column: x => x.ASSIGNED_ACCOUNT_ID,
                        principalTable: "MNTSYS_IDM_ACCOUNT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MNTSYS_MNT_MAINTENANCE_MNTSYS_IDM_ACCOUNT_COMPLETED_BY_ACCOUNT_ID",
                        column: x => x.COMPLETED_BY_ACCOUNT_ID,
                        principalTable: "MNTSYS_IDM_ACCOUNT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MNTSYS_MNT_MAINTENANCE_MNTSYS_MNT_EQUIPMENT_EQUIPMENT_ID",
                        column: x => x.EQUIPMENT_ID,
                        principalTable: "MNTSYS_MNT_EQUIPMENT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "MNTSYS_CAT_PLANT",
                columns: new[] { "ID", "CODE", "IS_ACTIVE", "NAME" },
                values: new object[,]
                {
                    { 1, "J1", true, "Planta J1" },
                    { 2, "J2", true, "Planta J2" },
                    { 3, "J3", true, "Planta J3" },
                    { 4, "J4", true, "Planta J4" },
                    { 5, "J5", true, "Planta J5" },
                    { 6, "J6", true, "Planta J6" }
                });

            migrationBuilder.InsertData(
                table: "MNTSYS_IDM_ROLE",
                columns: new[] { "ID", "NAME" },
                values: new object[,]
                {
                    { 1, "ADMIN" },
                    { 2, "READONLY" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_AUD_ACTIVITY_LOG_ACCOUNT_ID",
                table: "MNTSYS_AUD_ACTIVITY_LOG",
                column: "ACCOUNT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_AUD_ACTIVITY_LOG_ENTITY_ENTITY_ID",
                table: "MNTSYS_AUD_ACTIVITY_LOG",
                columns: new[] { "ENTITY", "ENTITY_ID" });

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_AUD_ACTIVITY_LOG_OCCURRED_AT",
                table: "MNTSYS_AUD_ACTIVITY_LOG",
                column: "OCCURRED_AT");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_CAT_EQUIPMENT_TYPE_NAME",
                table: "MNTSYS_CAT_EQUIPMENT_TYPE",
                column: "NAME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_CAT_PLANT_CODE",
                table: "MNTSYS_CAT_PLANT",
                column: "CODE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_CAT_PLANT_CLOSURE_PLANT_ID",
                table: "MNTSYS_CAT_PLANT_CLOSURE",
                column: "PLANT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_CAT_PLANT_CLOSURE_START_DATE_END_DATE",
                table: "MNTSYS_CAT_PLANT_CLOSURE",
                columns: new[] { "START_DATE", "END_DATE" });

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_IDM_ACCOUNT_DOMAIN_USER_NAME",
                table: "MNTSYS_IDM_ACCOUNT",
                column: "DOMAIN_USER_NAME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_IDM_ACCOUNT_EMAIL",
                table: "MNTSYS_IDM_ACCOUNT",
                column: "EMAIL",
                unique: true,
                filter: "[EMAIL] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_IDM_ACCOUNT_PLANT_PLANT_ID",
                table: "MNTSYS_IDM_ACCOUNT_PLANT",
                column: "PLANT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_IDM_ACCOUNT_ROLE_ROLE_ID",
                table: "MNTSYS_IDM_ACCOUNT_ROLE",
                column: "ROLE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_IDM_ROLE_NAME",
                table: "MNTSYS_IDM_ROLE",
                column: "NAME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_EQUIPMENT_CODE",
                table: "MNTSYS_MNT_EQUIPMENT",
                column: "CODE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_EQUIPMENT_EQUIPMENT_TYPE_ID",
                table: "MNTSYS_MNT_EQUIPMENT",
                column: "EQUIPMENT_TYPE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_EQUIPMENT_NEXT_DUE_MONTH_IS_ACTIVE",
                table: "MNTSYS_MNT_EQUIPMENT",
                columns: new[] { "NEXT_DUE_MONTH", "IS_ACTIVE" });

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_EQUIPMENT_PLANT_ID",
                table: "MNTSYS_MNT_EQUIPMENT",
                column: "PLANT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_MAINTENANCE_ASSIGNED_ACCOUNT_ID_PERIOD_MONTH",
                table: "MNTSYS_MNT_MAINTENANCE",
                columns: new[] { "ASSIGNED_ACCOUNT_ID", "PERIOD_MONTH" });

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_MAINTENANCE_COMPLETED_BY_ACCOUNT_ID",
                table: "MNTSYS_MNT_MAINTENANCE",
                column: "COMPLETED_BY_ACCOUNT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_MAINTENANCE_EQUIPMENT_ID_PERIOD_MONTH",
                table: "MNTSYS_MNT_MAINTENANCE",
                columns: new[] { "EQUIPMENT_ID", "PERIOD_MONTH" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MNTSYS_MNT_MAINTENANCE_STATUS_PERIOD_MONTH",
                table: "MNTSYS_MNT_MAINTENANCE",
                columns: new[] { "STATUS", "PERIOD_MONTH" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MNTSYS_AUD_ACTIVITY_LOG");

            migrationBuilder.DropTable(
                name: "MNTSYS_CAT_PLANT_CLOSURE");

            migrationBuilder.DropTable(
                name: "MNTSYS_IDM_ACCOUNT_PLANT");

            migrationBuilder.DropTable(
                name: "MNTSYS_IDM_ACCOUNT_ROLE");

            migrationBuilder.DropTable(
                name: "MNTSYS_MNT_MAINTENANCE");

            migrationBuilder.DropTable(
                name: "MNTSYS_IDM_ROLE");

            migrationBuilder.DropTable(
                name: "MNTSYS_IDM_ACCOUNT");

            migrationBuilder.DropTable(
                name: "MNTSYS_MNT_EQUIPMENT");

            migrationBuilder.DropTable(
                name: "MNTSYS_CAT_EQUIPMENT_TYPE");

            migrationBuilder.DropTable(
                name: "MNTSYS_CAT_PLANT");
        }
    }
}
