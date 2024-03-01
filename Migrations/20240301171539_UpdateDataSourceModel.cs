using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TsaEnergy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDataSourceModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataSourceItemModel_DataSourceModel_DataSourceid",
                table: "DataSourceItemModel");

            migrationBuilder.DropForeignKey(
                name: "FK_DataSourceModel_DataSourceItemModel_DataSourceItemModelid",
                table: "DataSourceModel");

            migrationBuilder.DropForeignKey(
                name: "FK_DataSourceModel_DataSourceModel_DataSourceModelid",
                table: "DataSourceModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DataSourceModel",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "Port",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "abClxEnableDataItem",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "abClxIpEndPoint",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "abClxName",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "abClxProcessorSlot",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "allenBradleyClxItem",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "allenBradleyClxName",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "allenBradleyPlc5Item",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "allenBradleyPlc5Name",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "allenBradleySlcItem",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "allenBradleySlcName",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "cipEnableDataItem",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "cipIpEndPoint",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "cipItemDimension",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "cipItemTag",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "cipItemType",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "cipName",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "laserScanner",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusDriverConnectionDataItem",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusEnableDataItem",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusIpEndPoint",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusName",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusPort",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusReadHoldingRegister",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusRegister",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusScanRate",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusTcpMaster",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusTcpSlave",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "modbusWriteHoldingRegister",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "mqttBroker",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "mqttConnection",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "mqttPublisher",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "mqttSubscriber",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "navtechRadar",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "navtechRadar2D",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "oem6Gps",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "oem6Simulator",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "radarConfiguration",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "readTimeMS",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "reconnectionAttempts",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "siemensDecodedBytes",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "siemensPlc",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "siemensSingleVariable",
                table: "DataSourceModel");

            migrationBuilder.DropColumn(
                name: "vmsController",
                table: "DataSourceModel");

            migrationBuilder.RenameTable(
                name: "DataSourceModel",
                newName: "DatasourceModel");

            migrationBuilder.RenameIndex(
                name: "IX_DataSourceModel_DataSourceModelid",
                table: "DatasourceModel",
                newName: "IX_DatasourceModel_DataSourceModelid");

            migrationBuilder.RenameIndex(
                name: "IX_DataSourceModel_DataSourceItemModelid",
                table: "DatasourceModel",
                newName: "IX_DatasourceModel_DataSourceItemModelid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DatasourceModel",
                table: "DatasourceModel",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_DataSourceItemModel_DatasourceModel_DataSourceid",
                table: "DataSourceItemModel",
                column: "DataSourceid",
                principalTable: "DatasourceModel",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DatasourceModel_DataSourceItemModel_DataSourceItemModelid",
                table: "DatasourceModel",
                column: "DataSourceItemModelid",
                principalTable: "DataSourceItemModel",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_DatasourceModel_DatasourceModel_DataSourceModelid",
                table: "DatasourceModel",
                column: "DataSourceModelid",
                principalTable: "DatasourceModel",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataSourceItemModel_DatasourceModel_DataSourceid",
                table: "DataSourceItemModel");

            migrationBuilder.DropForeignKey(
                name: "FK_DatasourceModel_DataSourceItemModel_DataSourceItemModelid",
                table: "DatasourceModel");

            migrationBuilder.DropForeignKey(
                name: "FK_DatasourceModel_DatasourceModel_DataSourceModelid",
                table: "DatasourceModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DatasourceModel",
                table: "DatasourceModel");

            migrationBuilder.RenameTable(
                name: "DatasourceModel",
                newName: "DataSourceModel");

            migrationBuilder.RenameIndex(
                name: "IX_DatasourceModel_DataSourceModelid",
                table: "DataSourceModel",
                newName: "IX_DataSourceModel_DataSourceModelid");

            migrationBuilder.RenameIndex(
                name: "IX_DatasourceModel_DataSourceItemModelid",
                table: "DataSourceModel",
                newName: "IX_DataSourceModel_DataSourceItemModelid");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Port",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "abClxEnableDataItem",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "abClxIpEndPoint",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "abClxName",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "abClxProcessorSlot",
                table: "DataSourceModel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "allenBradleyClxItem",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "allenBradleyClxName",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "allenBradleyPlc5Item",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "allenBradleyPlc5Name",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "allenBradleySlcItem",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "allenBradleySlcName",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cipEnableDataItem",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cipIpEndPoint",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "cipItemDimension",
                table: "DataSourceModel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "cipItemTag",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cipItemType",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cipName",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "laserScanner",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusDriverConnectionDataItem",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusEnableDataItem",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusIpEndPoint",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusName",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusPort",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusReadHoldingRegister",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusRegister",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusScanRate",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusTcpMaster",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusTcpSlave",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "modbusWriteHoldingRegister",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "mqttBroker",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "mqttConnection",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "mqttPublisher",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "mqttSubscriber",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "navtechRadar",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "navtechRadar2D",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "oem6Gps",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "oem6Simulator",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "radarConfiguration",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "readTimeMS",
                table: "DataSourceModel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "reconnectionAttempts",
                table: "DataSourceModel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "siemensDecodedBytes",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "siemensPlc",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "siemensSingleVariable",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "vmsController",
                table: "DataSourceModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DataSourceModel",
                table: "DataSourceModel",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_DataSourceItemModel_DataSourceModel_DataSourceid",
                table: "DataSourceItemModel",
                column: "DataSourceid",
                principalTable: "DataSourceModel",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DataSourceModel_DataSourceItemModel_DataSourceItemModelid",
                table: "DataSourceModel",
                column: "DataSourceItemModelid",
                principalTable: "DataSourceItemModel",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_DataSourceModel_DataSourceModel_DataSourceModelid",
                table: "DataSourceModel",
                column: "DataSourceModelid",
                principalTable: "DataSourceModel",
                principalColumn: "id");
        }
    }
}
