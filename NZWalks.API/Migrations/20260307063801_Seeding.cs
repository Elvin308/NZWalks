using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class Seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("a33426fd-a17a-410a-834a-f0e1413d9a37"), "NTL", "Northland", "https://www.northlandnz.com" },
                    { new Guid("b8ae0b0f-e7ad-490b-a05e-af337269de4b"), "AKL", "Auckland", "https://www.aucklandnz.com" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("a33426fd-a17a-410a-834a-f0e1413d9a37"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("b8ae0b0f-e7ad-490b-a05e-af337269de4b"));
        }
    }
}
