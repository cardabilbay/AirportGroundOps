using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AirportGroundOps.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateWithRefreshTokens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Flights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FlightNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    AircraftType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    RegistrationNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Origin = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Destination = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ScheduledArrival = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ActualArrival = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ScheduledDeparture = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ActualDeparture = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Gate = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                    ParkingPosition = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flights", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GroundTeams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TeamCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TeamName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TeamType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroundTeams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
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
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    GroundTeamId = table.Column<int>(type: "INTEGER", nullable: true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_GroundTeams_GroundTeamId",
                        column: x => x.GroundTeamId,
                        principalTable: "GroundTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TaskAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FlightId = table.Column<int>(type: "INTEGER", nullable: false),
                    GroundTeamId = table.Column<int>(type: "INTEGER", nullable: false),
                    TaskType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    CancellationReason = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskAssignments_Flights_FlightId",
                        column: x => x.FlightId,
                        principalTable: "Flights",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskAssignments_GroundTeams_GroundTeamId",
                        column: x => x.GroundTeamId,
                        principalTable: "GroundTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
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
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false)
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
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoleId = table.Column<Guid>(type: "TEXT", nullable: false)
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
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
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
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Token = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ReplacedByToken = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "GroundTeamId", "IsActive", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), 0, "46a78d89-12ff-4205-bcb5-1764dc275768", "admin@airport.com", true, "System Administrator", null, true, false, null, "ADMIN@AIRPORT.COM", "ADMIN@AIRPORT.COM", "AQAAAAIAAYagAAAAEKVjPGYvHeA11PFpPiMNm9D+f/QPbLZ5DLyNy7qwSXtbRwGuBXck3AtgoHdK3DPkkw==", null, false, "Admin", "6e804d4c-1ba0-460a-aaa7-f882b93915bc", false, "admin@airport.com" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), 0, "80de5f4c-480e-4596-a08f-82682f3d8f19", "supervisor1@airport.com", true, "Morning Shift Supervisor", null, true, false, null, "SUPERVISOR1@AIRPORT.COM", "SUPERVISOR1@AIRPORT.COM", "AQAAAAIAAYagAAAAEGL0Ye+HC+d9Tb4j1kKUPbDPi0UZg/9WZs4ey0ka7lNFhdGffeMLh0uyWmAXrechdQ==", null, false, "Supervisor", "3277b606-7775-44a0-bdde-7360ff1823a3", false, "supervisor1@airport.com" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), 0, "517f3fc6-dcb8-4556-ad07-62cf67762621", "supervisor2@airport.com", true, "Evening Shift Supervisor", null, true, false, null, "SUPERVISOR2@AIRPORT.COM", "SUPERVISOR2@AIRPORT.COM", "AQAAAAIAAYagAAAAEMmP4CoC08mSJA0fgifh0cWJkdE0gHyF3NiEEUb3XWxeMzYiQDiaZBArwcBzS4o/Ew==", null, false, "Supervisor", "8ffa3cda-f802-4ef3-8e08-bacf5cd2968a", false, "supervisor2@airport.com" }
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "Id", "ActualArrival", "ActualDeparture", "AircraftType", "Destination", "FlightNumber", "Gate", "Origin", "ParkingPosition", "RegistrationNumber", "ScheduledArrival", "ScheduledDeparture", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 29, 18, 36, 29, 6, DateTimeKind.Utc).AddTicks(9639), null, "Boeing 737-800", "LAX", "AA101", "A12", "JFK", "A12-P1", "N123AA", new DateTime(2026, 3, 29, 18, 6, 29, 6, DateTimeKind.Utc).AddTicks(9622), new DateTime(2026, 3, 29, 21, 6, 29, 6, DateTimeKind.Utc).AddTicks(9646), 2 },
                    { 2, new DateTime(2026, 3, 29, 19, 36, 29, 6, DateTimeKind.Utc).AddTicks(9652), null, "Airbus A320", "ORD", "DL205", "B5", "ATL", "B5-P2", "N456DL", new DateTime(2026, 3, 29, 19, 6, 29, 6, DateTimeKind.Utc).AddTicks(9651), new DateTime(2026, 3, 29, 22, 6, 29, 6, DateTimeKind.Utc).AddTicks(9653), 3 },
                    { 3, new DateTime(2026, 3, 29, 17, 36, 29, 6, DateTimeKind.Utc).AddTicks(9661), null, "Boeing 777-300ER", "LHR", "UA789", "C22", "SFO", "C22-P3", "N789UA", new DateTime(2026, 3, 29, 17, 6, 29, 6, DateTimeKind.Utc).AddTicks(9660), new DateTime(2026, 3, 29, 22, 36, 29, 6, DateTimeKind.Utc).AddTicks(9662), 4 },
                    { 4, new DateTime(2026, 3, 29, 16, 36, 29, 6, DateTimeKind.Utc).AddTicks(9666), null, "Boeing 737-700", "PHX", "SW456", "D8", "DEN", "D8-P4", "N321SW", new DateTime(2026, 3, 29, 16, 6, 29, 6, DateTimeKind.Utc).AddTicks(9665), new DateTime(2026, 3, 29, 20, 36, 29, 6, DateTimeKind.Utc).AddTicks(9667), 5 },
                    { 5, new DateTime(2026, 3, 29, 19, 46, 29, 6, DateTimeKind.Utc).AddTicks(9673), null, "Airbus A350-1000", "JFK", "BA112", "E15", "LHR", "E15-P5", "G-XWBA", new DateTime(2026, 3, 29, 19, 36, 29, 6, DateTimeKind.Utc).AddTicks(9670), new DateTime(2026, 3, 30, 4, 6, 29, 6, DateTimeKind.Utc).AddTicks(9674), 1 }
                });

            migrationBuilder.InsertData(
                table: "GroundTeams",
                columns: new[] { "Id", "IsActive", "TeamCode", "TeamName", "TeamType" },
                values: new object[,]
                {
                    { 1, true, "FUEL-01", "Alpha Fuel Services", "Fuel" },
                    { 2, true, "BAG-01", "Swift Baggage Handlers", "Baggage" },
                    { 3, true, "CLN-01", "Spotless Cabin Crew", "Cleaning" },
                    { 4, true, "CAT-01", "Sky Catering Services", "Catering" },
                    { 5, true, "MNT-01", "Tech Maintenance Unit", "Maintenance" },
                    { 6, true, "PSH-01", "Pushback Operations", "Pushback" },
                    { 7, true, "WTR-01", "Water & Waste Management", "WaterAndWaste" },
                    { 8, true, "GPU-01", "Ground Power Unit Team", "GroundPower" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "GroundTeamId", "IsActive", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444444"), 0, "c5a375dc-c149-4dde-8cfe-e18d87ede97d", "fuel.team@airport.com", true, "Fuel Team Lead", 1, true, false, null, "FUEL.TEAM@AIRPORT.COM", "FUEL.TEAM@AIRPORT.COM", "AQAAAAIAAYagAAAAEFWF3Og4kyhosRpPRH2Q1IzUfSx6uIMjboIKmLbCYbmFdDQX0j6xrVs2z8zBhXeGPQ==", null, false, "GroundTeam", "fe30edbe-9080-4457-b4c5-82c8cc756dc7", false, "fuel.team@airport.com" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), 0, "332f7d45-6291-4251-9657-bdeadb427815", "baggage.team@airport.com", true, "Baggage Handler Lead", 2, true, false, null, "BAGGAGE.TEAM@AIRPORT.COM", "BAGGAGE.TEAM@AIRPORT.COM", "AQAAAAIAAYagAAAAED4z4JxWDrwuD4KVDbB3/dQFwNyhXk+5tHnt3ycE7yOdgFHfdEoNPOwCGkWHH+mGFw==", null, false, "GroundTeam", "4dd4aa26-67fc-4fcd-ab41-565ac5a277c8", false, "baggage.team@airport.com" },
                    { new Guid("66666666-6666-6666-6666-666666666666"), 0, "9caafe46-1958-4fa1-9562-ff49185730b8", "cleaning.team@airport.com", true, "Cleaning Crew Lead", 3, true, false, null, "CLEANING.TEAM@AIRPORT.COM", "CLEANING.TEAM@AIRPORT.COM", "AQAAAAIAAYagAAAAEBZskb6ucUBMZJvsoU1PccLq3hUWTMGBBAVBmGJAg3AEnLXI8caYKu5E8TJPweHkmg==", null, false, "GroundTeam", "37706a44-f250-46bc-aa26-665ff86ebb58", false, "cleaning.team@airport.com" },
                    { new Guid("77777777-7777-7777-7777-777777777777"), 0, "d4c16699-4bdc-42ca-92ec-16daa9ff5c8c", "catering.team@airport.com", true, "Catering Services Lead", 4, true, false, null, "CATERING.TEAM@AIRPORT.COM", "CATERING.TEAM@AIRPORT.COM", "AQAAAAIAAYagAAAAEO5dK5hjdFIF33ktyWRBuVBtdHyRuObXbkz32ei3Oz/1c6dbS2ewOFUZvIttAYwzTA==", null, false, "GroundTeam", "23336866-2ffe-43ae-a6d9-4689fd298cbf", false, "catering.team@airport.com" },
                    { new Guid("88888888-8888-8888-8888-888888888888"), 0, "ad721a7b-e9fa-4198-b17b-a6d7ea4134b7", "maintenance.team@airport.com", true, "Maintenance Technician Lead", 5, true, false, null, "MAINTENANCE.TEAM@AIRPORT.COM", "MAINTENANCE.TEAM@AIRPORT.COM", "AQAAAAIAAYagAAAAEARdJuiUBSd/fEmErZfaE7mqwMVM+CytXlVGaUZ3LzbiU37ueMwCott4d78M5XWdFQ==", null, false, "GroundTeam", "e5c45f49-f25c-4926-b51c-c6846d313c5a", false, "maintenance.team@airport.com" },
                    { new Guid("99999999-9999-9999-9999-999999999999"), 0, "ee09e1a1-5475-427b-a75a-a00e51f354a3", "pushback.team@airport.com", true, "Pushback Operator Lead", 6, true, false, null, "PUSHBACK.TEAM@AIRPORT.COM", "PUSHBACK.TEAM@AIRPORT.COM", "AQAAAAIAAYagAAAAEPv+CtqrNlu6Uukbw761f9LkwLXZ3Z/MHyJl9ja7NwwcOSaJW1XegK5zSm8SE+hquw==", null, false, "GroundTeam", "6e5aacb2-a891-4bbe-a4b1-1bbf3d4fcfdd", false, "pushback.team@airport.com" },
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 0, "7da0549b-060f-4d18-b7a3-ed581cf1714e", "waterwaste.team@airport.com", true, "Water & Waste Operator", 7, true, false, null, "WATERWASTE.TEAM@AIRPORT.COM", "WATERWASTE.TEAM@AIRPORT.COM", "AQAAAAIAAYagAAAAEJt85387dhZnj1Dem5vloW4gxSMxTPt3IW0cRnaBtFvWwHoRDj4EL2IukpBrHbGM4g==", null, false, "GroundTeam", "f6bd5946-84fe-431b-a8a3-a778f42b2c23", false, "waterwaste.team@airport.com" },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 0, "c062bf73-4183-4f38-afcf-487ffa8aad38", "gpu.team@airport.com", true, "Ground Power Unit Operator", 8, true, false, null, "GPU.TEAM@AIRPORT.COM", "GPU.TEAM@AIRPORT.COM", "AQAAAAIAAYagAAAAELWEZ/nGwAnhHzag3eMEW0qb2nZvUdWJ9Hfj/LCKsgTRozoKp1DJMW/k+4N4Q/yUNQ==", null, false, "GroundTeam", "4ad3f84e-74e9-48c6-8fca-82cf3af6a08d", false, "gpu.team@airport.com" }
                });

            migrationBuilder.InsertData(
                table: "TaskAssignments",
                columns: new[] { "Id", "CancellationReason", "CompletedAt", "FlightId", "GroundTeamId", "Notes", "StartedAt", "Status", "TaskType" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 3, 29, 19, 18, 29, 6, DateTimeKind.Utc).AddTicks(9687), 1, 2, "Unloaded 150 bags successfully", new DateTime(2026, 3, 29, 18, 48, 29, 6, DateTimeKind.Utc).AddTicks(9686), "Completed", "BaggageUnloading" },
                    { 2, null, new DateTime(2026, 3, 29, 19, 36, 29, 6, DateTimeKind.Utc).AddTicks(9858), 1, 3, "Cabin cleaned and restocked", new DateTime(2026, 3, 29, 18, 54, 29, 6, DateTimeKind.Utc).AddTicks(9858), "Completed", "CabinCleaning" },
                    { 3, null, null, 1, 4, "Loading meals for return flight", new DateTime(2026, 3, 29, 19, 48, 29, 6, DateTimeKind.Utc).AddTicks(9860), "InProgress", "CateringService" },
                    { 4, null, null, 1, 1, null, null, "Pending", "Refueling" },
                    { 5, null, null, 1, 2, null, null, "Pending", "BaggageLoading" },
                    { 6, null, null, 2, 7, "Waste removal in progress", new DateTime(2026, 3, 29, 19, 42, 29, 6, DateTimeKind.Utc).AddTicks(9899), "InProgress", "WasteRemoval" },
                    { 7, null, null, 2, 2, "Team en route to gate", null, "Accepted", "BaggageUnloading" },
                    { 8, null, new DateTime(2026, 3, 29, 19, 42, 29, 6, DateTimeKind.Utc).AddTicks(9956), 2, 8, "GPU connected and operational", new DateTime(2026, 3, 29, 19, 36, 29, 6, DateTimeKind.Utc).AddTicks(9954), "Completed", "GroundPowerConnection" },
                    { 9, null, new DateTime(2026, 3, 29, 18, 54, 29, 6, DateTimeKind.Utc).AddTicks(9960), 3, 1, "Topped up to 85% capacity", new DateTime(2026, 3, 29, 18, 6, 29, 6, DateTimeKind.Utc).AddTicks(9958), "Completed", "Refueling" },
                    { 10, null, new DateTime(2026, 3, 29, 19, 18, 29, 6, DateTimeKind.Utc).AddTicks(9971), 3, 2, "280 bags loaded", new DateTime(2026, 3, 29, 18, 36, 29, 6, DateTimeKind.Utc).AddTicks(9967), "Completed", "BaggageLoading" },
                    { 11, null, null, 3, 5, "Final checks underway", new DateTime(2026, 3, 29, 19, 36, 29, 6, DateTimeKind.Utc).AddTicks(9973), "InProgress", "PreFlightCheck" },
                    { 12, null, new DateTime(2026, 3, 29, 18, 36, 29, 6, DateTimeKind.Utc).AddTicks(9991), 3, 4, "Full catering load complete", new DateTime(2026, 3, 29, 17, 54, 29, 6, DateTimeKind.Utc).AddTicks(9978), "Completed", "CateringService" },
                    { 13, null, null, 4, 6, "Tug positioned and ready", null, "Accepted", "PushbackOperation" },
                    { 14, null, null, 4, 8, "Awaiting pushback clearance", null, "Pending", "GroundPowerDisconnection" },
                    { 15, null, new DateTime(2026, 3, 29, 17, 6, 29, 7, DateTimeKind.Utc).AddTicks(14), 4, 7, "Fresh water tanks full", new DateTime(2026, 3, 29, 16, 36, 29, 7, DateTimeKind.Utc).AddTicks(10), "Completed", "WaterServicing" },
                    { 16, null, null, 5, 8, "Standby for aircraft arrival", null, "Pending", "GroundPowerConnection" },
                    { 17, null, null, 5, 2, "Equipment staged at gate", null, "Pending", "BaggageUnloading" },
                    { 18, null, null, 5, 3, "Cleaning crew on standby", null, "Pending", "CabinCleaning" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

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
                name: "IX_AspNetUsers_GroundTeamId",
                table: "AspNetUsers",
                column: "GroundTeamId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Flights_FlightNumber",
                table: "Flights",
                column: "FlightNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Flights_Status",
                table: "Flights",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_GroundTeams_TeamCode",
                table: "GroundTeams",
                column: "TeamCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroundTeams_TeamType",
                table: "GroundTeams",
                column: "TeamType");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignments_FlightId_TaskType",
                table: "TaskAssignments",
                columns: new[] { "FlightId", "TaskType" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignments_GroundTeamId",
                table: "TaskAssignments",
                column: "GroundTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignments_Status",
                table: "TaskAssignments",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "TaskAssignments");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Flights");

            migrationBuilder.DropTable(
                name: "GroundTeams");
        }
    }
}
