using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAccommodationTypesAndHotelRooms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM Accommodations WHERE AccommodationTypeId IN (2, 3))
                    THROW 51001, 'Reclassify existing house and room listings before changing accommodation types.', 1;
                """);

            migrationBuilder.AddColumn<string>(
                name: "RoomNumber",
                table: "Accommodations",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AccommodationTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Vikendica");

            migrationBuilder.UpdateData(
                table: "AccommodationTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Hotel");

            // SQL Server must compile these statements after RoomNumber exists in the migration script.
            migrationBuilder.Sql("""
                EXEC(N'CREATE UNIQUE INDEX [IX_Accommodations_OwnerId_Name_RoomNumber]
                    ON [Accommodations] ([OwnerId], [Name], [RoomNumber])
                    WHERE [RoomNumber] IS NOT NULL AND [IsDeleted] = 0');
                EXEC(N'ALTER TABLE [Accommodations] ADD CONSTRAINT [CK_Accommodations_HotelRoom]
                    CHECK (([AccommodationTypeId] = 3 AND [RoomNumber] IS NOT NULL AND LEN(TRIM([RoomNumber])) > 0)
                        OR ([AccommodationTypeId] <> 3 AND [RoomNumber] IS NULL))');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM Accommodations WHERE AccommodationTypeId IN (2, 3))
                    THROW 51002, 'Reclassify existing cottage and hotel listings before reverting accommodation types.', 1;
                """);

            migrationBuilder.DropIndex(
                name: "IX_Accommodations_OwnerId_Name_RoomNumber",
                table: "Accommodations");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Accommodations_HotelRoom",
                table: "Accommodations");

            migrationBuilder.DropColumn(
                name: "RoomNumber",
                table: "Accommodations");

            migrationBuilder.UpdateData(
                table: "AccommodationTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Kuća");

            migrationBuilder.UpdateData(
                table: "AccommodationTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Soba");

        }
    }
}
