using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddPricePerHourToUser : Migration
    {
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.AddColumn<decimal>(
				name: "PricePerHour",
				table: "User",
				type: "decimal(18,2)",
				nullable: true); // nullable để tránh lỗi khi bảng đã có data
		}

		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropColumn(
				name: "PricePerHour",
				table: "User");
		}

	}
}
