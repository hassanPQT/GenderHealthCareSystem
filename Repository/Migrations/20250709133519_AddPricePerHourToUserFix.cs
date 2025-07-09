using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations
{
	public partial class AddPricePerHourToUserFix : Migration
	{
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			// Thêm cột PricePerHour vào bảng User
			migrationBuilder.AddColumn<decimal>(
				name: "PricePerHour",
				table: "User",
				type: "decimal(18,2)", // kiểu dữ liệu decimal
				nullable: true // để tránh lỗi với dữ liệu cũ
			);
		}

		protected override void Down(MigrationBuilder migrationBuilder)
		{
			// Xóa cột PricePerHour khi rollback migration
			migrationBuilder.DropColumn(
				name: "PricePerHour",
				table: "User"
			);
		}
	}
}
