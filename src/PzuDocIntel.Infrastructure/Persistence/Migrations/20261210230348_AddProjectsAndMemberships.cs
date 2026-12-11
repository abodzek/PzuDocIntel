using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PzuDocIntel.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectsAndMemberships : Migration
    {
        private static readonly Guid DefaultProjectId = new("22222222-2222-2222-2222-222222222222");
        private static readonly Guid DefaultUserId = new("11111111-1111-1111-1111-111111111111");

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DocumentTypes_Code",
                table: "DocumentTypes");

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Code", "Name", "Description", "IsActive", "CreatedAtUtc", "UpdatedAtUtc" },
                values: new object[]
                {
                    DefaultProjectId,
                    "DEFAULT",
                    "Projekt domyślny",
                    "Sandbox utworzony przy migracji izolacji projektów.",
                    true,
                    DateTimeOffset.Parse("2026-12-10T00:00:00Z"),
                    DateTimeOffset.Parse("2026-12-10T00:00:00Z")
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "DisplayName", "IsActive", "CreatedAtUtc" },
                values: new object[]
                {
                    DefaultUserId,
                    "admin@docintel.local",
                    "Dev Admin",
                    true,
                    DateTimeOffset.Parse("2026-12-10T00:00:00Z")
                });

            migrationBuilder.CreateTable(
                name: "ProjectMemberships",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Roles = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectMemberships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectMemberships_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectMemberships_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ProjectMemberships",
                columns: new[] { "Id", "ProjectId", "UserId", "Roles", "CreatedAtUtc" },
                values: new object[]
                {
                    new Guid("33333333-3333-3333-3333-333333333333"),
                    DefaultProjectId,
                    DefaultUserId,
                    7, // Administrator | Designer | Verifier
                    DateTimeOffset.Parse("2026-12-10T00:00:00Z")
                });

            migrationBuilder.AddColumn<Guid>(
                name: "ProjectId",
                table: "DocumentTypes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: DefaultProjectId);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTypes_ProjectId_Code",
                table: "DocumentTypes",
                columns: new[] { "ProjectId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentSchemas_DocumentTypeId",
                table: "DocumentSchemas",
                column: "DocumentTypeId",
                unique: true,
                filter: "[IsCurrent] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMemberships_ProjectId_UserId",
                table: "ProjectMemberships",
                columns: new[] { "ProjectId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMemberships_UserId",
                table: "ProjectMemberships",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Code",
                table: "Projects",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentTypes_Projects_ProjectId",
                table: "DocumentTypes",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentTypes_Projects_ProjectId",
                table: "DocumentTypes");

            migrationBuilder.DropTable(
                name: "ProjectMemberships");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_DocumentTypes_ProjectId_Code",
                table: "DocumentTypes");

            migrationBuilder.DropIndex(
                name: "IX_DocumentSchemas_DocumentTypeId",
                table: "DocumentSchemas");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "DocumentTypes");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTypes_Code",
                table: "DocumentTypes",
                column: "Code",
                unique: true);
        }
    }
}
