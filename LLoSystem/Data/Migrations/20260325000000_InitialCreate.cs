using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LLoSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "活动总系统",
                columns: table => new
                {
                    system_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    system_name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_活动总系统", x => x.system_id);
                });

            migrationBuilder.CreateTable(
                name: "参与者",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    user_name = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    contact_info = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    role = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_参与者", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "地区",
                columns: table => new
                {
                    region_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    region_name = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    region_desc = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    system_id = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_地区", x => x.region_id);
                    table.ForeignKey(
                        name: "FK_地区_活动总系统_system_id",
                        column: x => x.system_id,
                        principalTable: "活动总系统",
                        principalColumn: "system_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "主办方",
                columns: table => new
                {
                    sponsor_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    position = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    contact_address = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    phone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    username = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    password_hash = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    region_id = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_主办方", x => x.sponsor_id);
                    table.ForeignKey(
                        name: "FK_主办方_地区_region_id",
                        column: x => x.region_id,
                        principalTable: "地区",
                        principalColumn: "region_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LLO_活动",
                columns: table => new
                {
                    activity_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    time = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ticket_price = table.Column<decimal>(type: "TEXT", maxLength: 10, nullable: true),
                    region_id = table.Column<int>(type: "INTEGER", nullable: false),
                    sponsor_id = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LLO_活动", x => x.activity_id);
                    table.ForeignKey(
                        name: "FK_LLO_活动_地区_region_id",
                        column: x => x.region_id,
                        principalTable: "地区",
                        principalColumn: "region_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LLO_活动_主办方_sponsor_id",
                        column: x => x.sponsor_id,
                        principalTable: "主办方",
                        principalColumn: "sponsor_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "查看记录",
                columns: table => new
                {
                    view_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    activity_id = table.Column<int>(type: "INTEGER", nullable: false),
                    user_id = table.Column<int>(type: "INTEGER", nullable: false),
                    view_time = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_查看记录", x => x.view_id);
                    table.ForeignKey(
                        name: "FK_查看记录_LLO_活动_activity_id",
                        column: x => x.activity_id,
                        principalTable: "LLO_活动",
                        principalColumn: "activity_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_查看记录_参与者_user_id",
                        column: x => x.user_id,
                        principalTable: "参与者",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_地区_system_id",
                table: "地区",
                column: "system_id");

            migrationBuilder.CreateIndex(
                name: "IX_主办方_region_id",
                table: "主办方",
                column: "region_id");

            migrationBuilder.CreateIndex(
                name: "IX_LLO_活动_region_id",
                table: "LLO_活动",
                column: "region_id");

            migrationBuilder.CreateIndex(
                name: "IX_LLO_活动_sponsor_id",
                table: "LLO_活动",
                column: "sponsor_id");

            migrationBuilder.CreateIndex(
                name: "IX_查看记录_activity_id",
                table: "查看记录",
                column: "activity_id");

            migrationBuilder.CreateIndex(
                name: "IX_查看记录_user_id",
                table: "查看记录",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "查看记录");

            migrationBuilder.DropTable(
                name: "LLO_活动");

            migrationBuilder.DropTable(
                name: "地区");

            migrationBuilder.DropTable(
                name: "主办方");

            migrationBuilder.DropTable(
                name: "活动总系统");

            migrationBuilder.DropTable(
                name: "参与者");
        }
    }
}