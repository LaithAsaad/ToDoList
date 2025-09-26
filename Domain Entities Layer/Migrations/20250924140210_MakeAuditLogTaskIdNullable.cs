using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Domain_Entities_Layer.Migrations
{
    public partial class MakeAuditLogTaskIdNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    category_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nchar(50)", fixedLength: true, maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "nchar(255)", fixedLength: true, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.category_id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nchar(50)", fixedLength: true, maxLength: 50, nullable: false),
                    last_name = table.Column<string>(type: "nchar(50)", fixedLength: true, maxLength: 50, nullable: false),
                    email = table.Column<string>(type: "nchar(50)", fixedLength: true, maxLength: 50, nullable: false),
                    password = table.Column<string>(type: "nchar(100)", fixedLength: true, maxLength: 100, nullable: false),
                    role = table.Column<string>(type: "nchar(50)", fixedLength: true, maxLength: 50, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "Task",
                columns: table => new
                {
                    task_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nchar(50)", fixedLength: true, maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "nchar(255)", fixedLength: true, maxLength: 255, nullable: false),
                    status = table.Column<bool>(type: "bit", nullable: false),
                    priority = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: false),
                    created_by_user = table.Column<int>(type: "int", nullable: false),
                    completed_by_user = table.Column<int>(type: "int", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    completed_at = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Task", x => x.task_id);
                    table.ForeignKey(
                        name: "FK_Task_Category",
                        column: x => x.category_id,
                        principalTable: "Category",
                        principalColumn: "category_id");
                    table.ForeignKey(
                        name: "FK_Task_User",
                        column: x => x.created_by_user,
                        principalTable: "User",
                        principalColumn: "user_id");
                    table.ForeignKey(
                        name: "FK_Task_User1",
                        column: x => x.completed_by_user,
                        principalTable: "User",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    log_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    task_id = table.Column<int>(type: "int", nullable: true),
                    action = table.Column<string>(type: "nchar(50)", fixedLength: true, maxLength: 50, nullable: false),
                    date = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs_1", x => x.log_id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Task",
                        column: x => x.task_id,
                        principalTable: "Task",
                        principalColumn: "task_id");
                    table.ForeignKey(
                        name: "FK_AuditLogs_User",
                        column: x => x.user_id,
                        principalTable: "User",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_task_id",
                table: "AuditLogs",
                column: "task_id");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_user_id",
                table: "AuditLogs",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Task_category_id",
                table: "Task",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_Task_completed_by_user",
                table: "Task",
                column: "completed_by_user");

            migrationBuilder.CreateIndex(
                name: "IX_Task_created_by_user",
                table: "Task",
                column: "created_by_user");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "Task");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
