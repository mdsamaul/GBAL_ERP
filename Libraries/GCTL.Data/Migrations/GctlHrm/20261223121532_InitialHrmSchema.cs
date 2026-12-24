using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GCTL.Data.Migrations.GctlHrm
{
    /// <inheritdoc />
    public partial class InitialHrmSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CA_Def_Country",
                columns: table => new
                {
                    CountryId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TC = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    IOCCode = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    ISOCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CA_Def_C__10D1609FCC9EB6C2", x => x.CountryId);
                });

            migrationBuilder.CreateTable(
                name: "CA_Def_Currency",
                columns: table => new
                {
                    CurrencyId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TC = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrencyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DecimalPlaces = table.Column<int>(type: "int", nullable: true),
                    NegativeFormat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CA_Def_C__14470AF02F499A13", x => x.CurrencyId);
                });

            migrationBuilder.CreateTable(
                name: "Core_AccessCode",
                columns: table => new
                {
                    AccessId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccessCodeId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MenuId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AccessCodeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TitleCheck = table.Column<bool>(type: "bit", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheckAdd = table.Column<bool>(type: "bit", nullable: false),
                    CheckEdit = table.Column<bool>(type: "bit", nullable: false),
                    CheckDelete = table.Column<bool>(type: "bit", nullable: false),
                    CheckPrint = table.Column<bool>(type: "bit", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OrderBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    MenuText = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ControllerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ViewName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UserType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: "Employee")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Core_Acc__4130D05F6FE386D9", x => x.AccessId);
                });

            migrationBuilder.CreateTable(
                name: "Core_Branch",
                columns: table => new
                {
                    BranchCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BranchName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    BanglaBranch = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AddressBangla = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Core_Branch", x => x.BranchCode);
                });

            migrationBuilder.CreateTable(
                name: "Core_Company",
                columns: table => new
                {
                    CompanyCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CompanyShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ImgTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    City = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    State = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone1 = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Phone2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HotLine = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    URL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TIN = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BackImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BaseCurrency = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    LUser = table.Column<string>(type: "nchar(100)", fixedLength: true, maxLength: 100, nullable: true),
                    LDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CompanyBanglaName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AddressBangla = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Core_Com__11A0134A0BB79B17", x => x.CompanyCode);
                });

            migrationBuilder.CreateTable(
                name: "Core_MenuTab",
                columns: table => new
                {
                    AutoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MenuId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OrderBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    ControllerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ViewName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Core_MenuTab", x => x.AutoId);
                });

            migrationBuilder.CreateTable(
                name: "Core_Notice",
                columns: table => new
                {
                    Tc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoticeID = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NoticeTitle = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NoticeDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    EntryDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    PriorityLevel = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Core_Not__3214E468E2E25DDF", x => x.Tc);
                });

            migrationBuilder.CreateTable(
                name: "Core_PeriodInfo",
                columns: table => new
                {
                    TC = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeriodInfoId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PeriodName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PeriodNameAdj = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Core_PeriodInfo", x => x.TC);
                });

            migrationBuilder.CreateTable(
                name: "Core_UserInfo",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    username = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Status = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    AccessCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmployeeID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DOB = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    OffPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PerPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OffEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    PerEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SingleSession = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EntryDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    WorkStation = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FactoryID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CustomerID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsMobile = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SecureCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Core_UserInfo", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Core_UserLog",
                columns: table => new
                {
                    ULogID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoginDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LogoutDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    username = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    WorkStation = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    LMIP = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    SessionId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Core_UserLog", x => x.ULogID);
                });

            migrationBuilder.CreateTable(
                name: "Country",
                columns: table => new
                {
                    CountryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CountryName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LIP = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(NULL)"),
                    DeletedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Country__10D160BFC8D37DA6", x => x.CountryID);
                });

            migrationBuilder.CreateTable(
                name: "DeleteHistory",
                columns: table => new
                {
                    AutoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DHID = table.Column<decimal>(type: "numeric(18,0)", nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(90)", maxLength: 90, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(90)", maxLength: 90, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserInfoEmployeeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Field1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field5 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field6 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field7 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field8 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field9 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field10 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field11 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field12 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field13 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field14 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field15 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field16 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field17 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field18 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field19 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field20 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field21 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field22 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field23 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field24 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field25 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field26 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field27 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field28 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field29 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field30 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field31 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field32 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field33 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field34 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field35 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field36 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field37 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field38 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field39 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field40 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field41 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field42 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field43 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field44 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field45 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field46 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field47 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field48 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field49 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field50 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field51 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field52 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field53 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field54 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field55 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field56 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field57 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field58 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field59 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field60 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field61 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field62 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field63 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field64 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field65 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field66 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field67 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field68 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field69 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field70 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field71 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field72 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field73 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field74 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field75 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field76 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field77 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field78 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field79 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field80 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field81 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field82 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field83 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field84 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field85 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field86 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field87 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field88 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field89 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field90 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field91 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field92 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field93 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field94 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field95 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field96 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field97 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field98 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field99 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Field100 = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeleteHi__6B2329055CA6EA80", x => x.AutoId);
                });

            migrationBuilder.CreateTable(
                name: "HRM_ATD_Shift",
                columns: table => new
                {
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShiftCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShiftName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShiftShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ShiftStartTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    ShiftEndTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    LateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    AbsentTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    WEF = table.Column<DateTime>(type: "datetime", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    ShiftTypeID = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    LunchInTime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValue: new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    LunchOutTime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValue: new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    LunchBreakHour = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_ATD___385EFE482423D0E1", x => x.autoId);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_BloodGroup",
                columns: table => new
                {
                    BloodGroupCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BloodGroup = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    banglaBloodGroup = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_Def___861C39E592FAF458", x => x.BloodGroupCode);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_Department",
                columns: table => new
                {
                    DepartmentCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DepartmentShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    BanglaDepartment = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BanglaShortName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_Def___6EA8896CD5B659AF", x => x.DepartmentCode);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_Designation",
                columns: table => new
                {
                    DesignationCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DesignationName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DesignationShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GradeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    StepNoId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BanglaDesignation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BanglaShortName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRM_Def_Designation", x => x.DesignationCode);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_Division",
                columns: table => new
                {
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DivisionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BranchCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DivisionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DivisionShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_Def___385EFE4850708DC4", x => x.autoId);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_EmployeeStatus",
                columns: table => new
                {
                    EmployeeStatusId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeStatusCode = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRM_Def_EmployeeStatus", x => x.EmployeeStatusId);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_EmpType",
                columns: table => new
                {
                    EmpTypeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmpTypeShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRM_Def_EmpType", x => x.EmpTypeCode);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_GradeType",
                columns: table => new
                {
                    GradeTypeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AutoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BanglaGradeType = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_Def___314515D954D042E7", x => x.GradeTypeID);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_MaritalStatus",
                columns: table => new
                {
                    MaritalStatusCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaritalStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_Def___22B5C4190FB313A5", x => x.MaritalStatusCode);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_Nationality",
                columns: table => new
                {
                    NationalityCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nationality = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_Def___1E433F0CF323C852", x => x.NationalityCode);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_Religion",
                columns: table => new
                {
                    ReligionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Religion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRM_Def_Religion_1", x => x.ReligionCode);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Def_Sex",
                columns: table => new
                {
                    SexCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sex = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_Def___91EA025F7B3072CB", x => x.SexCode);
                });

            migrationBuilder.CreateTable(
                name: "HRM_EIS_Def_DisbursementMethod",
                columns: table => new
                {
                    TC = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisbursementMethodId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisbursementMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRM_EIS_Def_DisbursementMethod", x => x.TC);
                });

            migrationBuilder.CreateTable(
                name: "HRM_EIS_Def_EmploymentNature",
                columns: table => new
                {
                    TC = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmploymentNatureId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmploymentNature = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRM_EIS_Def_EmploymentNature", x => x.TC);
                });

            migrationBuilder.CreateTable(
                name: "HRM_EmpDigitalSignature",
                columns: table => new
                {
                    autoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DigitalSignature = table.Column<byte[]>(type: "image", nullable: false),
                    ImgType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImgSize = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRM_EmpDigitalSignature", x => x.autoId);
                });

            migrationBuilder.CreateTable(
                name: "HRM_Employee",
                columns: table => new
                {
                    EmployeeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FatherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MotherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirthCertificate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DateOfBirthOrginal = table.Column<DateTime>(type: "datetime", nullable: true),
                    BirthCertificateNo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PlaceOfBirth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SexCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BloodGroupCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NationalityCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NationalIDNO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReligionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaritalStatusCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MarriageDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    NoOfSon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NoOfDaughters = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CardNo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserInfoEmployeeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PersonalEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TinNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ExtraCurriActivities = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstNameBangla = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastNameBangla = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BranchCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FathersOccupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MothersOccupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Spouse = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_Empl__7AD04FF19978A4A8", x => x.EmployeeID);
                });

            migrationBuilder.CreateTable(
                name: "HRM_EmployeeOfficialInfo",
                columns: table => new
                {
                    autoId = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BranchCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DivisionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DepartmentCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DesignationCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmpTypeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GradeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmploymentNatureId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GrossSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrencyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaymentPeriodID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisbursementMethodId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShiftCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReportingTo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HOD = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MobileNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AppointmentLetterNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AppointmentLetterDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    JoiningDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    JoiningSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProbationPeriodType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProbationPeriod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConfirmeDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CompanyCode_Session = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserInfoEmployeeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StepNoId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TecnicalSkillTypeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SalaryScaleID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContractEndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    SectionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LineCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AttendenceID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsExpatriate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ExpatriateBasicSalary = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    ExpatriateHouseRent = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    ExpatriateConveyance = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    ExpatriateMedical = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    LFA = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    MobileAllowance = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    ConfirmationRefNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProbationEffectDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ModeOfPaymentInBankPercentage = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    IsLunchBilEligible = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IsOverTimeEligible = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IsExtraDutyEligible = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IsGovtHolidayEligible = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsAttendanceBonusEligible = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PayID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ClientID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsOverTimeEligibleOnlyWeekend = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: ""),
                    IsOverTimeEligibleHoliday = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: ""),
                    IsOverTimeEligibleRegular = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: ""),
                    IsSanitaryEmployee = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HRM_Empl__385EFE486BD821FB", x => x.autoId);
                });

            migrationBuilder.CreateTable(
                name: "HRM_EmployeePhoto",
                columns: table => new
                {
                    autoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Photo = table.Column<byte[]>(type: "image", nullable: false),
                    ImgType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImgSize = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRM_EmployeePhoto", x => x.autoId);
                });

            migrationBuilder.CreateTable(
                name: "NoticeDocumentFile",
                columns: table => new
                {
                    Tc = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoticeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Photo = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ImgType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImgSize = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__NoticeDo__3214E46882A5CBC4", x => x.Tc);
                });

            migrationBuilder.CreateTable(
                name: "Sales_Customer",
                columns: table => new
                {
                    CustomerID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerCompany = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CustomerAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OpeningBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ContatPerson1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Designation1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    phone1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContatPerson2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Designation2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    phone2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContatPerson3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Designation3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    phone3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreditLImit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FAX = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    URL = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Email1 = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Email2 = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Email3 = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CustomerType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SalesPersonID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    BIN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LUser = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LMAC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CountryId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StateOrProvince = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VatRegNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Tin = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DevitOrCredit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OpeningDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CustomerPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerDigitalSignature = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("TC", x => x.CustomerID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Company_CompanyCode",
                table: "Core_Company",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_Core_Company_Code",
                table: "Core_Company",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_CoreUserLog_SessionId",
                table: "Core_UserLog",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "UQ__Country__E056F20171F05A26",
                table: "Country",
                column: "CountryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Country__E056F201AAE41B2C",
                table: "Country",
                column: "CountryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_EmployeeHRM_Employee_EmployeeId_FName_DOB_FatherName",
                table: "HRM_Employee",
                columns: new[] { "EmployeeID", "FirstName", "DateOfBirthOrginal", "FatherName" },
                unique: true,
                filter: "[FirstName] IS NOT NULL AND [DateOfBirthOrginal] IS NOT NULL AND [FatherName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_EmployeeOfficialInfo_EmployeeId",
                table: "HRM_EmployeeOfficialInfo",
                column: "EmployeeID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customer_CompanyCode",
                table: "Sales_Customer",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_CustomerType",
                table: "Sales_Customer",
                column: "CustomerType");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_Customer_CustomerID",
                table: "Sales_Customer",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_Customer_Id_Perf",
                table: "Sales_Customer",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_Customer_Type",
                table: "Sales_Customer",
                column: "CustomerType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CA_Def_Country");

            migrationBuilder.DropTable(
                name: "CA_Def_Currency");

            migrationBuilder.DropTable(
                name: "Core_AccessCode");

            migrationBuilder.DropTable(
                name: "Core_Branch");

            migrationBuilder.DropTable(
                name: "Core_Company");

            migrationBuilder.DropTable(
                name: "Core_MenuTab");

            migrationBuilder.DropTable(
                name: "Core_Notice");

            migrationBuilder.DropTable(
                name: "Core_PeriodInfo");

            migrationBuilder.DropTable(
                name: "Core_UserInfo");

            migrationBuilder.DropTable(
                name: "Core_UserLog");

            migrationBuilder.DropTable(
                name: "Country");

            migrationBuilder.DropTable(
                name: "DeleteHistory");

            migrationBuilder.DropTable(
                name: "HRM_ATD_Shift");

            migrationBuilder.DropTable(
                name: "HRM_Def_BloodGroup");

            migrationBuilder.DropTable(
                name: "HRM_Def_Department");

            migrationBuilder.DropTable(
                name: "HRM_Def_Designation");

            migrationBuilder.DropTable(
                name: "HRM_Def_Division");

            migrationBuilder.DropTable(
                name: "HRM_Def_EmployeeStatus");

            migrationBuilder.DropTable(
                name: "HRM_Def_EmpType");

            migrationBuilder.DropTable(
                name: "HRM_Def_GradeType");

            migrationBuilder.DropTable(
                name: "HRM_Def_MaritalStatus");

            migrationBuilder.DropTable(
                name: "HRM_Def_Nationality");

            migrationBuilder.DropTable(
                name: "HRM_Def_Religion");

            migrationBuilder.DropTable(
                name: "HRM_Def_Sex");

            migrationBuilder.DropTable(
                name: "HRM_EIS_Def_DisbursementMethod");

            migrationBuilder.DropTable(
                name: "HRM_EIS_Def_EmploymentNature");

            migrationBuilder.DropTable(
                name: "HRM_EmpDigitalSignature");

            migrationBuilder.DropTable(
                name: "HRM_Employee");

            migrationBuilder.DropTable(
                name: "HRM_EmployeeOfficialInfo");

            migrationBuilder.DropTable(
                name: "HRM_EmployeePhoto");

            migrationBuilder.DropTable(
                name: "NoticeDocumentFile");

            migrationBuilder.DropTable(
                name: "Sales_Customer");
        }
    }
}
