using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TsaEnergy.Migrations
{
    /// <inheritdoc />
    public partial class AssetParent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "idAssetParent",
                table: "Asset",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "idAssetParent",
                table: "Asset");
        }
    }
}
