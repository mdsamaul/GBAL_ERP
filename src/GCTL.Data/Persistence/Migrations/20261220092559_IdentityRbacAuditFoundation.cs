using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GCTL.Data.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class IdentityRbacAuditFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAtUtc",
                table: "AspNetUsers",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "AspNetUsers",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "AspNetUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                table: "AspNetUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "AspNetUsers",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "PendingActivation");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAtUtc",
                table: "AspNetUsers",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "AspNetUsers",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAtUtc",
                table: "AspNetRoles",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "AspNetRoles",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsProtected",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSystemRole",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAtUtc",
                table: "AspNetRoles",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "AspNetRoles",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GCTL_AuditEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActorUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Action = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Module = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    TimestampUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CorrelationId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    ChangeMetadata = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GCTL_AuditEvents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GCTL_Permissions",
                columns: table => new
                {
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Module = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GCTL_Permissions", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "GCTL_RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    PermissionName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GCTL_RolePermissions", x => new { x.RoleId, x.PermissionName });
                    table.ForeignKey(
                        name: "FK_GCTL_RolePermissions_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GCTL_RolePermissions_GCTL_Permissions_PermissionName",
                        column: x => x.PermissionName,
                        principalTable: "GCTL_Permissions",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAtUtc", "CreatedBy", "IsActive", "IsProtected", "IsSystemRole", "Name", "NormalizedName", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { "74f860ea-7d79-4c36-b7f2-4acdaf08d001", "gctl-system-role-74f860ea-7d79-4c36-b7f2-4acdaf08d001", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, true, true, true, "Super Admin", "SUPER ADMIN", null, null },
                    { "74f860ea-7d79-4c36-b7f2-4acdaf08d002", "gctl-system-role-74f860ea-7d79-4c36-b7f2-4acdaf08d002", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, true, true, true, "Administrator", "ADMINISTRATOR", null, null }
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAtUtc", "CreatedBy", "IsActive", "IsSystemRole", "Name", "NormalizedName", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { "74f860ea-7d79-4c36-b7f2-4acdaf08d003", "gctl-system-role-74f860ea-7d79-4c36-b7f2-4acdaf08d003", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, true, true, "Management", "MANAGEMENT", null, null },
                    { "74f860ea-7d79-4c36-b7f2-4acdaf08d004", "gctl-system-role-74f860ea-7d79-4c36-b7f2-4acdaf08d004", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, true, true, "Department Manager", "DEPARTMENT MANAGER", null, null },
                    { "74f860ea-7d79-4c36-b7f2-4acdaf08d005", "gctl-system-role-74f860ea-7d79-4c36-b7f2-4acdaf08d005", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, true, true, "Supervisor", "SUPERVISOR", null, null },
                    { "74f860ea-7d79-4c36-b7f2-4acdaf08d006", "gctl-system-role-74f860ea-7d79-4c36-b7f2-4acdaf08d006", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, true, true, "Employee", "EMPLOYEE", null, null },
                    { "74f860ea-7d79-4c36-b7f2-4acdaf08d007", "gctl-system-role-74f860ea-7d79-4c36-b7f2-4acdaf08d007", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, true, true, "Auditor", "AUDITOR", null, null }
                });

            migrationBuilder.InsertData(
                table: "GCTL_Permissions",
                columns: new[] { "Name", "Action", "Description", "IsSystem", "Module" },
                values: new object[,]
                {
                    { "Audit.Export", "Export", "Export audit events.", true, "Audit" },
                    { "Audit.View", "View", "Search audit events.", true, "Audit" },
                    { "Inventory.Adjust", "Adjust", "Adjust inventory balances.", true, "Inventory" },
                    { "Inventory.View", "View", "View inventory records.", true, "Inventory" },
                    { "Product.Approve", "Approve", "Approve product records.", true, "Product" },
                    { "Product.Create", "Create", "Create product records.", true, "Product" },
                    { "Product.Delete", "Delete", "Delete product records.", true, "Product" },
                    { "Product.Update", "Update", "Update product records.", true, "Product" },
                    { "Product.View", "View", "View product records.", true, "Product" },
                    { "Purchase.Approve", "Approve", "Approve purchase records.", true, "Purchase" },
                    { "Purchase.Create", "Create", "Create purchase records.", true, "Purchase" },
                    { "Purchase.View", "View", "View purchase records.", true, "Purchase" },
                    { "Role.AssignPermission", "AssignPermission", "Assign and remove role permissions.", true, "Role" },
                    { "Role.Create", "Create", "Create roles.", true, "Role" },
                    { "Role.Delete", "Delete", "Delete unprotected roles.", true, "Role" },
                    { "Role.Update", "Update", "Update role metadata.", true, "Role" },
                    { "Role.View", "View", "View roles and permissions.", true, "Role" },
                    { "User.AssignRole", "AssignRole", "Assign and remove user roles.", true, "User" },
                    { "User.Create", "Create", "Create user accounts.", true, "User" },
                    { "User.Delete", "Delete", "Delete user accounts.", true, "User" },
                    { "User.Update", "Update", "Update user profiles and status.", true, "User" },
                    { "User.View", "View", "View user accounts.", true, "User" }
                });

            migrationBuilder.InsertData(
                table: "GCTL_RolePermissions",
                columns: new[] { "PermissionName", "RoleId" },
                values: new object[,]
                {
                    { "Audit.Export", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Audit.View", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Inventory.Adjust", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Inventory.View", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Product.Approve", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Product.Create", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Product.Delete", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Product.Update", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Product.View", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Purchase.Approve", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Purchase.Create", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Purchase.View", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Role.AssignPermission", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Role.Create", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Role.Delete", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Role.Update", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "Role.View", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "User.AssignRole", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "User.Create", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "User.Delete", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "User.Update", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" },
                    { "User.View", "74f860ea-7d79-4c36-b7f2-4acdaf08d001" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_GCTL_AuditEvents_ActorUserId_TimestampUtc",
                table: "GCTL_AuditEvents",
                columns: new[] { "ActorUserId", "TimestampUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_GCTL_AuditEvents_Module_Action_TimestampUtc",
                table: "GCTL_AuditEvents",
                columns: new[] { "Module", "Action", "TimestampUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_GCTL_AuditEvents_TimestampUtc",
                table: "GCTL_AuditEvents",
                column: "TimestampUtc");

            migrationBuilder.CreateIndex(
                name: "IX_GCTL_Permissions_Module_Action",
                table: "GCTL_Permissions",
                columns: new[] { "Module", "Action" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GCTL_RolePermissions_PermissionName",
                table: "GCTL_RolePermissions",
                column: "PermissionName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GCTL_AuditEvents");

            migrationBuilder.DropTable(
                name: "GCTL_RolePermissions");

            migrationBuilder.DropTable(
                name: "GCTL_Permissions");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "74f860ea-7d79-4c36-b7f2-4acdaf08d001");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "74f860ea-7d79-4c36-b7f2-4acdaf08d002");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "74f860ea-7d79-4c36-b7f2-4acdaf08d003");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "74f860ea-7d79-4c36-b7f2-4acdaf08d004");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "74f860ea-7d79-4c36-b7f2-4acdaf08d005");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "74f860ea-7d79-4c36-b7f2-4acdaf08d006");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "74f860ea-7d79-4c36-b7f2-4acdaf08d007");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "IsProtected",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "IsSystemRole",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "AspNetRoles");
        }
    }
}
