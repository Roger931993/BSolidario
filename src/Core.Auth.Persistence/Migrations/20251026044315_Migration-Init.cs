using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Auth.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MigrationInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "api_log_auth_header",
                columns: table => new
                {
                    api_log_auth_header_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    request_method = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    request_url = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    response_code = table.Column<int>(type: "int", nullable: true),
                    id_tracking = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_api_log_auth_header", x => x.api_log_auth_header_id);
                });

            migrationBuilder.CreateTable(
                name: "api_log_auth_detail",
                columns: table => new
                {
                    api_log_auth_detail_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    api_log_auth_header_id = table.Column<int>(type: "int", nullable: true),
                    status_code = table.Column<int>(type: "int", nullable: true),
                    type_process = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    data_message = table.Column<string>(type: "text", maxLength: 300, nullable: true),
                    process_component = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_api_log_auth_detail", x => x.api_log_auth_detail_id);
                    table.ForeignKey(
                        name: "fk_auth_header_detail",
                        column: x => x.api_log_auth_header_id,
                        principalTable: "api_log_auth_header",
                        principalColumn: "api_log_auth_header_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_api_log_auth_detail_api_log_auth_header_id",
                table: "api_log_auth_detail",
                column: "api_log_auth_header_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "api_log_auth_detail");

            migrationBuilder.DropTable(
                name: "api_log_auth_header");
        }
    }
}
