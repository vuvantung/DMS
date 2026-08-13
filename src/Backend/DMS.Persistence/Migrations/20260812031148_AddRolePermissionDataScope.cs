using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DMS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRolePermissionDataScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Actions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Actions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Roles_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Module = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ActionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permissions_Actions_ActionId",
                        column: x => x.ActionId,
                        principalTable: "Actions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataScope = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "Code", "CreatedAt", "CreatedBy", "Description", "IsActive", "Name", "SortOrder", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111001"), "VIEW", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "View action", true, "View", 1, null, null },
                    { new Guid("11111111-1111-1111-1111-111111111002"), "ADD", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Add action", true, "Add", 2, null, null },
                    { new Guid("11111111-1111-1111-1111-111111111003"), "EDIT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit action", true, "Edit", 3, null, null },
                    { new Guid("11111111-1111-1111-1111-111111111004"), "DELETE", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Delete action", true, "Delete", 4, null, null },
                    { new Guid("11111111-1111-1111-1111-111111111005"), "EXPORT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Export action", true, "Export", 5, null, null }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "ActionId", "Code", "CreatedAt", "CreatedBy", "Description", "IsActive", "Module", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-000000000001"), new Guid("11111111-1111-1111-1111-111111111001"), "COMPANY_VIEW", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "View companies", true, "COMPANY", "View companies", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000002"), new Guid("11111111-1111-1111-1111-111111111002"), "COMPANY_ADD", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Add companies", true, "COMPANY", "Add companies", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000003"), new Guid("11111111-1111-1111-1111-111111111003"), "COMPANY_EDIT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit companies", true, "COMPANY", "Edit companies", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000004"), new Guid("11111111-1111-1111-1111-111111111004"), "COMPANY_DELETE", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Delete companies", true, "COMPANY", "Delete companies", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000005"), new Guid("11111111-1111-1111-1111-111111111005"), "COMPANY_EXPORT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Export companies", true, "COMPANY", "Export companies", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000006"), new Guid("11111111-1111-1111-1111-111111111001"), "BRANCH_VIEW", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "View branches", true, "BRANCH", "View branches", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000007"), new Guid("11111111-1111-1111-1111-111111111002"), "BRANCH_ADD", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Add branches", true, "BRANCH", "Add branches", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000008"), new Guid("11111111-1111-1111-1111-111111111003"), "BRANCH_EDIT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit branches", true, "BRANCH", "Edit branches", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000009"), new Guid("11111111-1111-1111-1111-111111111004"), "BRANCH_DELETE", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Delete branches", true, "BRANCH", "Delete branches", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000010"), new Guid("11111111-1111-1111-1111-111111111005"), "BRANCH_EXPORT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Export branches", true, "BRANCH", "Export branches", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000011"), new Guid("11111111-1111-1111-1111-111111111001"), "DEPARTMENT_VIEW", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "View departments", true, "DEPARTMENT", "View departments", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000012"), new Guid("11111111-1111-1111-1111-111111111002"), "DEPARTMENT_ADD", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Add departments", true, "DEPARTMENT", "Add departments", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000013"), new Guid("11111111-1111-1111-1111-111111111003"), "DEPARTMENT_EDIT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit departments", true, "DEPARTMENT", "Edit departments", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000014"), new Guid("11111111-1111-1111-1111-111111111004"), "DEPARTMENT_DELETE", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Delete departments", true, "DEPARTMENT", "Delete departments", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000015"), new Guid("11111111-1111-1111-1111-111111111005"), "DEPARTMENT_EXPORT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Export departments", true, "DEPARTMENT", "Export departments", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000016"), new Guid("11111111-1111-1111-1111-111111111001"), "POSITION_VIEW", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "View positions", true, "POSITION", "View positions", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000017"), new Guid("11111111-1111-1111-1111-111111111002"), "POSITION_ADD", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Add positions", true, "POSITION", "Add positions", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000018"), new Guid("11111111-1111-1111-1111-111111111003"), "POSITION_EDIT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit positions", true, "POSITION", "Edit positions", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000019"), new Guid("11111111-1111-1111-1111-111111111004"), "POSITION_DELETE", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Delete positions", true, "POSITION", "Delete positions", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000020"), new Guid("11111111-1111-1111-1111-111111111005"), "POSITION_EXPORT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Export positions", true, "POSITION", "Export positions", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000021"), new Guid("11111111-1111-1111-1111-111111111001"), "USER_VIEW", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "View users", true, "USER", "View users", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000022"), new Guid("11111111-1111-1111-1111-111111111002"), "USER_ADD", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Add users", true, "USER", "Add users", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000023"), new Guid("11111111-1111-1111-1111-111111111003"), "USER_EDIT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit users", true, "USER", "Edit users", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000024"), new Guid("11111111-1111-1111-1111-111111111004"), "USER_DELETE", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Delete users", true, "USER", "Delete users", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000025"), new Guid("11111111-1111-1111-1111-111111111005"), "USER_EXPORT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Export users", true, "USER", "Export users", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000026"), new Guid("11111111-1111-1111-1111-111111111001"), "ROLE_VIEW", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "View roles", true, "ROLE", "View roles", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000027"), new Guid("11111111-1111-1111-1111-111111111002"), "ROLE_ADD", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Add roles", true, "ROLE", "Add roles", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000028"), new Guid("11111111-1111-1111-1111-111111111003"), "ROLE_EDIT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Edit roles", true, "ROLE", "Edit roles", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000029"), new Guid("11111111-1111-1111-1111-111111111004"), "ROLE_DELETE", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Delete roles", true, "ROLE", "Delete roles", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000030"), new Guid("11111111-1111-1111-1111-111111111005"), "ROLE_EXPORT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Export roles", true, "ROLE", "Export roles", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000031"), new Guid("11111111-1111-1111-1111-111111111001"), "PERMISSION_VIEW", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "View permissions", true, "PERMISSION", "View permissions", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000032"), new Guid("11111111-1111-1111-1111-111111111005"), "PERMISSION_EXPORT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Export permissions", true, "PERMISSION", "Export permissions", null, null },
                    { new Guid("22222222-2222-2222-2222-000000000033"), new Guid("11111111-1111-1111-1111-111111111001"), "ACTION_VIEW", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "View actions", true, "ACTION", "View actions", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Actions_Code",
                table: "Actions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_ActionId",
                table: "Permissions",
                column: "ActionId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Code",
                table: "Permissions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Module",
                table: "Permissions",
                column: "Module");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId_PermissionId",
                table: "RolePermissions",
                columns: new[] { "RoleId", "PermissionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_CompanyId_Code",
                table: "Roles",
                columns: new[] { "CompanyId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId_RoleId",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Actions");
        }
    }
}
