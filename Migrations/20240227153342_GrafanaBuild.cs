using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TsaEnergy.Migrations
{
    /// <inheritdoc />
    public partial class GrafanaBuild : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Asset",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idAsset = table.Column<int>(type: "int", nullable: false),
                    idAssetParent = table.Column<int>(type: "int", nullable: true),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    shortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asset", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Dashboards",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    grafanaCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    nameAsset = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dashboards", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "DataSourceAndItem",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataSource = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataSourceAndItem", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Grafana",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    uid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    style = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    timezone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    editable = table.Column<bool>(type: "bit", nullable: false),
                    hideControls = table.Column<bool>(type: "bit", nullable: false),
                    graphTooltip = table.Column<int>(type: "int", nullable: false),
                    refresh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    schemaVersion = table.Column<int>(type: "int", nullable: false),
                    version = table.Column<int>(type: "int", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grafana", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "OpcDa",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    opcDaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaServer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaProgId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpcDa", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "opcDaItem",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    opcDaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaProgId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaItemId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tableName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    triggerTimeInMilliseconds = table.Column<int>(type: "int", nullable: false),
                    triggerVarianceInPercentage = table.Column<double>(type: "float", nullable: false),
                    opcDaConversionRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaEU = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaConversionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_opcDaItem", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "SqlDataSource",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    sqlDataSource = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlEndPoint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlPw = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlAutentication = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlDataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SqlDataSource", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "SystemParameters",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: false),
                    data = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemParameters", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "TableControls",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameTable = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameColumnsX = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameColumnsY = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    typeGraph = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tagName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableControls", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PanelsGrafana",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    uid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    gridPos_x = table.Column<int>(type: "int", nullable: false),
                    gridPos_y = table.Column<int>(type: "int", nullable: false),
                    gridPos_w = table.Column<int>(type: "int", nullable: false),
                    gridPos_h = table.Column<int>(type: "int", nullable: false),
                    mode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    editable = table.Column<bool>(type: "bit", nullable: false),
                    datasource = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    annotate = table.Column<bool>(type: "bit", nullable: false),
                    dashboard = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    table = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    amount = table.Column<int>(type: "int", nullable: false),
                    columnsX = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    columnsY = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GrafanaId = table.Column<int>(type: "int", nullable: true),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelsGrafana", x => x.id);
                    table.ForeignKey(
                        name: "FK_PanelsGrafana_Grafana_GrafanaId",
                        column: x => x.GrafanaId,
                        principalTable: "Grafana",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "DataSourceItemModel",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataItemGroup = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataSourceid = table.Column<int>(type: "int", nullable: false),
                    EngiUnit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConversionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaProgId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaItemId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaSampleThreshold = table.Column<int>(type: "int", nullable: false),
                    opcDaSampleValueThreshold = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaConversionRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    qstTable = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipServerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipItemTag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipItemType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipItemDataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipItemDimension = table.Column<int>(type: "int", nullable: false),
                    tableName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    triggerTimeInMilliseconds = table.Column<int>(type: "int", nullable: false),
                    triggerVarianceInPercentage = table.Column<double>(type: "float", nullable: false),
                    cipConversionRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    isConnected = table.Column<bool>(type: "bit", nullable: false),
                    abClxTag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    abClxServerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    abClxIsReadOnly = table.Column<bool>(type: "bit", nullable: false),
                    abClxLength = table.Column<int>(type: "int", nullable: false),
                    abClxDataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    itemConversionRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AbclxEU = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AbclxConversionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusDataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusUnitId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusStartAdress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusLength = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbustriggerTimeInMilliseconds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbustriggerVarianceInPercentage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusitemConversionRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataSourceItemModelid = table.Column<int>(type: "int", nullable: true),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataSourceItemModel", x => x.id);
                    table.ForeignKey(
                        name: "FK_DataSourceItemModel_DataSourceItemModel_DataSourceItemModelid",
                        column: x => x.DataSourceItemModelid,
                        principalTable: "DataSourceItemModel",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "DataSourceModel",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    dataSourceName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dataBaseType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dataSourceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dataSourceDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dataType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    allenBradleyClxName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    allenBradleyClxItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    allenBradleyPlc5Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    allenBradleyPlc5Item = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    allenBradleySlcName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    allenBradleySlcItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusRegister = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusTcpSlave = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusReadHoldingRegister = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusTcpMaster = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusWriteHoldingRegister = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    mqttBroker = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    mqttConnection = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    mqttPublisher = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    mqttSubscriber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    navtechRadar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    navtechRadar2D = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    radarConfiguration = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    oem6Gps = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    oem6Simulator = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaServer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opcDaProgId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlDataSource = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlEndPoint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlDataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlPw = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlAutentication = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipIpEndPoint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipEnableDataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipItemTag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipItemType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cipItemDimension = table.Column<int>(type: "int", nullable: false),
                    siemensDecodedBytes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    siemensPlc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    siemensSingleVariable = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    laserScanner = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    vmsController = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    questServerIp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    questTableName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    questDbUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    questDbPass = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlServerIp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlTableName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlDbUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sqlDbPass = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VariableName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpressionString = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ipEndpointName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    commandInCSV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Port = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    abClxName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    abClxIpEndPoint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    abClxEnableDataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    abClxProcessorSlot = table.Column<int>(type: "int", nullable: false),
                    readTimeMS = table.Column<int>(type: "int", nullable: false),
                    reconnectionAttempts = table.Column<int>(type: "int", nullable: false),
                    modbusName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusIpEndPoint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusPort = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusScanRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusEnableDataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modbusDriverConnectionDataItem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataSourceItemModelid = table.Column<int>(type: "int", nullable: true),
                    DataSourceModelid = table.Column<int>(type: "int", nullable: true),
                    createdBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    modifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataSourceModel", x => x.id);
                    table.ForeignKey(
                        name: "FK_DataSourceModel_DataSourceItemModel_DataSourceItemModelid",
                        column: x => x.DataSourceItemModelid,
                        principalTable: "DataSourceItemModel",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_DataSourceModel_DataSourceModel_DataSourceModelid",
                        column: x => x.DataSourceModelid,
                        principalTable: "DataSourceModel",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DataSourceItemModel_DataSourceid",
                table: "DataSourceItemModel",
                column: "DataSourceid");

            migrationBuilder.CreateIndex(
                name: "IX_DataSourceItemModel_DataSourceItemModelid",
                table: "DataSourceItemModel",
                column: "DataSourceItemModelid");

            migrationBuilder.CreateIndex(
                name: "IX_DataSourceModel_DataSourceItemModelid",
                table: "DataSourceModel",
                column: "DataSourceItemModelid");

            migrationBuilder.CreateIndex(
                name: "IX_DataSourceModel_DataSourceModelid",
                table: "DataSourceModel",
                column: "DataSourceModelid");

            migrationBuilder.CreateIndex(
                name: "IX_PanelsGrafana_GrafanaId",
                table: "PanelsGrafana",
                column: "GrafanaId");

            migrationBuilder.AddForeignKey(
                name: "FK_DataSourceItemModel_DataSourceModel_DataSourceid",
                table: "DataSourceItemModel",
                column: "DataSourceid",
                principalTable: "DataSourceModel",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataSourceItemModel_DataSourceModel_DataSourceid",
                table: "DataSourceItemModel");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Asset");

            migrationBuilder.DropTable(
                name: "Dashboards");

            migrationBuilder.DropTable(
                name: "DataSourceAndItem");

            migrationBuilder.DropTable(
                name: "OpcDa");

            migrationBuilder.DropTable(
                name: "opcDaItem");

            migrationBuilder.DropTable(
                name: "PanelsGrafana");

            migrationBuilder.DropTable(
                name: "SqlDataSource");

            migrationBuilder.DropTable(
                name: "SystemParameters");

            migrationBuilder.DropTable(
                name: "TableControls");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Grafana");

            migrationBuilder.DropTable(
                name: "DataSourceModel");

            migrationBuilder.DropTable(
                name: "DataSourceItemModel");
        }
    }
}
