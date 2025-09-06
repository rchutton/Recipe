using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recipe.API.Migrations
{
    /// <inheritdoc />
    public partial class RemovalOfHardCodedAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "IsActive", "LastLoginAt", "LastName", "PasswordHash", "Role", "Username" },
                values: new object[] { 1, new DateTime(2025, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc), "admin@recipeapi.com", "Admin", true, null, "User", "$2a$11$8Z9QX5JrJ5F1kV7wE8X.VuJ7QpD8K2F1nN5L6P9R3S8T4U7V2W9X0Y", "Admin", "admin" });
        }
    }
}
