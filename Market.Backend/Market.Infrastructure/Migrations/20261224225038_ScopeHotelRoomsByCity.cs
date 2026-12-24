using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ScopeHotelRoomsByCity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // CityId belongs to the address. An indexed view enforces uniqueness across both tables.
            migrationBuilder.Sql("""
                SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;
                SET NUMERIC_ROUNDABORT OFF;
                EXEC(N'CREATE VIEW [dbo].[HotelRoomKeys] WITH SCHEMABINDING AS
                    SELECT a.[OwnerId], d.[CityId], a.[Name], a.[RoomNumber]
                    FROM [dbo].[Accommodations] AS a
                    INNER JOIN [dbo].[AccommodationAddresses] AS d ON d.[AccommodationId] = a.[Id]
                    WHERE a.[RoomNumber] IS NOT NULL AND a.[IsDeleted] = 0 AND d.[IsDeleted] = 0');
                EXEC(N'CREATE UNIQUE CLUSTERED INDEX [IX_HotelRoomKeys_OwnerId_CityId_Name_RoomNumber]
                    ON [dbo].[HotelRoomKeys] ([OwnerId], [CityId], [Name], [RoomNumber])');
                """);

            migrationBuilder.DropIndex(
                name: "IX_Accommodations_OwnerId_Name_RoomNumber",
                table: "Accommodations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Accommodations_OwnerId_Name_RoomNumber",
                table: "Accommodations",
                columns: new[] { "OwnerId", "Name", "RoomNumber" },
                unique: true,
                filter: "[RoomNumber] IS NOT NULL AND [IsDeleted] = 0");

            migrationBuilder.Sql("DROP VIEW [dbo].[HotelRoomKeys]");
        }
    }
}
