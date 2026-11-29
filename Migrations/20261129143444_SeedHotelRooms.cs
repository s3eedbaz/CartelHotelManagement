using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CartelHotelManagement.Migrations;

/// <inheritdoc />
public partial class _20261129143444_SeedHotelRooms : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "RoomTypes",
            columns: new[] { "Id", "Capacity", "Description", "Name", "PricePerNight" },
            values: new object[,]
            {
                { 1, 2, "Comfortable standard room.", "Standard", 50m },
                { 2, 3, "Elegant deluxe room with extra comfort.", "Deluxe", 100m },
                { 3, 5, "Luxury suite with spacious living area.", "Suite", 180m }
            });

        migrationBuilder.InsertData(
            table: "Rooms",
            columns: new[] { "Id", "Description", "IsAvailable", "RoomNumber", "RoomTypeId" },
            values: new object[,]
            {
                { 1, "Standard room on first floor.", true, "101", 1 },
                { 2, "Standard room on first floor.", true, "102", 1 },
                { 3, "Deluxe room on second floor.", true, "201", 2 },
                { 4, "Deluxe room on second floor.", true, "202", 2 },
                { 5, "Luxury suite on third floor.", true, "301", 3 },
                { 6, "Luxury suite on third floor.", true, "302", 3 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Rooms",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Rooms",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Rooms",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Rooms",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Rooms",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Rooms",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "RoomTypes",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "RoomTypes",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "RoomTypes",
            keyColumn: "Id",
            keyValue: 3);
    }
}
