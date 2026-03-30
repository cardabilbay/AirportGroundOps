using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using TaskStatusEnum = AirportGroundOps.Core.Enums.TaskStatus;

namespace AirportGroundOps.Infrastructure.Data
{
    public class AirportDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public AirportDbContext(DbContextOptions<AirportDbContext> options) : base(options)
        {
        }

        public DbSet<Flight> Flights { get; set; }
        public DbSet<GroundTeam> GroundTeams { get; set; }
        public DbSet<TaskAssignment> TaskAssignments { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Identity tables to use GUID keys
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(50);
                entity.HasOne(e => e.GroundTeam)
                    .WithMany(t => t.Members)
                    .HasForeignKey(e => e.GroundTeamId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Flight>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FlightNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.AircraftType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.RegistrationNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Origin).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Destination).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Gate).HasMaxLength(10);
                entity.Property(e => e.ParkingPosition).HasMaxLength(10);
                entity.HasIndex(e => e.FlightNumber);
                entity.HasIndex(e => e.Status);
            });

            modelBuilder.Entity<GroundTeam>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TeamCode).IsRequired().HasMaxLength(20);
                entity.Property(e => e.TeamName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TeamType).HasConversion<string>().HasMaxLength(50);
                entity.HasIndex(e => e.TeamCode).IsUnique();
                entity.HasIndex(e => e.TeamType);
            });

            modelBuilder.Entity<TaskAssignment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TaskType).HasConversion<string>().HasMaxLength(50);
                entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
                entity.HasOne(e => e.Flight)
                    .WithMany(f => f.TaskAssignments)
                    .HasForeignKey(e => e.FlightId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.GroundTeam)
                    .WithMany(t => t.TaskAssignments)
                    .HasForeignKey(e => e.GroundTeamId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => new { e.FlightId, e.TaskType });
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Token).IsRequired().HasMaxLength(256);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.ExpiresAt).IsRequired();
                entity.Property(e => e.ReplacedByToken).HasMaxLength(256);
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => e.Token).IsUnique();
                entity.HasIndex(e => e.UserId);
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // ============================================================================
            // SEED PASSWORD: "Airport123!"
            // All users have the same password: "Airport123!"
            // ============================================================================
            const string seedPassword = "Airport123!";
            var hasher = new PasswordHasher<ApplicationUser>();

            // Admin users
            var adminUser = new ApplicationUser
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                UserName = "admin@airport.com",
                NormalizedUserName = "ADMIN@AIRPORT.COM",
                Email = "admin@airport.com",
                NormalizedEmail = "ADMIN@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "System Administrator",
                Role = UserRole.Admin,
                IsActive = true,
                GroundTeamId = null,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            adminUser.PasswordHash = hasher.HashPassword(adminUser, seedPassword);

            // Supervisor users
            var supervisor1 = new ApplicationUser
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                UserName = "supervisor1@airport.com",
                NormalizedUserName = "SUPERVISOR1@AIRPORT.COM",
                Email = "supervisor1@airport.com",
                NormalizedEmail = "SUPERVISOR1@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Morning Shift Supervisor",
                Role = UserRole.Supervisor,
                IsActive = true,
                GroundTeamId = null,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            supervisor1.PasswordHash = hasher.HashPassword(supervisor1, seedPassword);

            var supervisor2 = new ApplicationUser
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                UserName = "supervisor2@airport.com",
                NormalizedUserName = "SUPERVISOR2@AIRPORT.COM",
                Email = "supervisor2@airport.com",
                NormalizedEmail = "SUPERVISOR2@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Evening Shift Supervisor",
                Role = UserRole.Supervisor,
                IsActive = true,
                GroundTeamId = null,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            supervisor2.PasswordHash = hasher.HashPassword(supervisor2, seedPassword);

            // Ground Teams
            var fuelTeam = new GroundTeam
            {
                Id = 1,
                TeamCode = "FUEL-01",
                TeamName = "Alpha Fuel Services",
                TeamType = TeamType.Fuel,
                IsActive = true
            };

            var baggageTeam = new GroundTeam
            {
                Id = 2,
                TeamCode = "BAG-01",
                TeamName = "Swift Baggage Handlers",
                TeamType = TeamType.Baggage,
                IsActive = true
            };

            var cleaningTeam = new GroundTeam
            {
                Id = 3,
                TeamCode = "CLN-01",
                TeamName = "Spotless Cabin Crew",
                TeamType = TeamType.Cleaning,
                IsActive = true
            };

            var cateringTeam = new GroundTeam
            {
                Id = 4,
                TeamCode = "CAT-01",
                TeamName = "Sky Catering Services",
                TeamType = TeamType.Catering,
                IsActive = true
            };

            var maintenanceTeam = new GroundTeam
            {
                Id = 5,
                TeamCode = "MNT-01",
                TeamName = "Tech Maintenance Unit",
                TeamType = TeamType.Maintenance,
                IsActive = true
            };

            var pushbackTeam = new GroundTeam
            {
                Id = 6,
                TeamCode = "PSH-01",
                TeamName = "Pushback Operations",
                TeamType = TeamType.Pushback,
                IsActive = true
            };

            var waterWasteTeam = new GroundTeam
            {
                Id = 7,
                TeamCode = "WTR-01",
                TeamName = "Water & Waste Management",
                TeamType = TeamType.WaterAndWaste,
                IsActive = true
            };

            var gpuTeam = new GroundTeam
            {
                Id = 8,
                TeamCode = "GPU-01",
                TeamName = "Ground Power Unit Team",
                TeamType = TeamType.GroundPower,
                IsActive = true
            };

            // Ground Team Users (members of specific teams)
            var fuelUser = new ApplicationUser
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                UserName = "fuel.team@airport.com",
                NormalizedUserName = "FUEL.TEAM@AIRPORT.COM",
                Email = "fuel.team@airport.com",
                NormalizedEmail = "FUEL.TEAM@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Fuel Team Lead",
                Role = UserRole.GroundTeam,
                IsActive = true,
                GroundTeamId = 1,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            fuelUser.PasswordHash = hasher.HashPassword(fuelUser, seedPassword);

            var baggageUser = new ApplicationUser
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                UserName = "baggage.team@airport.com",
                NormalizedUserName = "BAGGAGE.TEAM@AIRPORT.COM",
                Email = "baggage.team@airport.com",
                NormalizedEmail = "BAGGAGE.TEAM@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Baggage Handler Lead",
                Role = UserRole.GroundTeam,
                IsActive = true,
                GroundTeamId = 2,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            baggageUser.PasswordHash = hasher.HashPassword(baggageUser, seedPassword);

            var cleaningUser = new ApplicationUser
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                UserName = "cleaning.team@airport.com",
                NormalizedUserName = "CLEANING.TEAM@AIRPORT.COM",
                Email = "cleaning.team@airport.com",
                NormalizedEmail = "CLEANING.TEAM@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Cleaning Crew Lead",
                Role = UserRole.GroundTeam,
                IsActive = true,
                GroundTeamId = 3,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            cleaningUser.PasswordHash = hasher.HashPassword(cleaningUser, seedPassword);

            var cateringUser = new ApplicationUser
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                UserName = "catering.team@airport.com",
                NormalizedUserName = "CATERING.TEAM@AIRPORT.COM",
                Email = "catering.team@airport.com",
                NormalizedEmail = "CATERING.TEAM@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Catering Services Lead",
                Role = UserRole.GroundTeam,
                IsActive = true,
                GroundTeamId = 4,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            cateringUser.PasswordHash = hasher.HashPassword(cateringUser, seedPassword);

            var maintenanceUser = new ApplicationUser
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888888"),
                UserName = "maintenance.team@airport.com",
                NormalizedUserName = "MAINTENANCE.TEAM@AIRPORT.COM",
                Email = "maintenance.team@airport.com",
                NormalizedEmail = "MAINTENANCE.TEAM@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Maintenance Technician Lead",
                Role = UserRole.GroundTeam,
                IsActive = true,
                GroundTeamId = 5,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            maintenanceUser.PasswordHash = hasher.HashPassword(maintenanceUser, seedPassword);

            var pushbackUser = new ApplicationUser
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999999"),
                UserName = "pushback.team@airport.com",
                NormalizedUserName = "PUSHBACK.TEAM@AIRPORT.COM",
                Email = "pushback.team@airport.com",
                NormalizedEmail = "PUSHBACK.TEAM@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Pushback Operator Lead",
                Role = UserRole.GroundTeam,
                IsActive = true,
                GroundTeamId = 6,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            pushbackUser.PasswordHash = hasher.HashPassword(pushbackUser, seedPassword);

            var waterWasteUser = new ApplicationUser
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                UserName = "waterwaste.team@airport.com",
                NormalizedUserName = "WATERWASTE.TEAM@AIRPORT.COM",
                Email = "waterwaste.team@airport.com",
                NormalizedEmail = "WATERWASTE.TEAM@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Water & Waste Operator",
                Role = UserRole.GroundTeam,
                IsActive = true,
                GroundTeamId = 7,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            waterWasteUser.PasswordHash = hasher.HashPassword(waterWasteUser, seedPassword);

            var gpuUser = new ApplicationUser
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                UserName = "gpu.team@airport.com",
                NormalizedUserName = "GPU.TEAM@AIRPORT.COM",
                Email = "gpu.team@airport.com",
                NormalizedEmail = "GPU.TEAM@AIRPORT.COM",
                EmailConfirmed = true,
                FullName = "Ground Power Unit Operator",
                Role = UserRole.GroundTeam,
                IsActive = true,
                GroundTeamId = 8,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            gpuUser.PasswordHash = hasher.HashPassword(gpuUser, seedPassword);

            // Flights - Sample flights at different stages
            var flight1 = new Flight
            {
                Id = 1,
                FlightNumber = "AA101",
                AircraftType = "Boeing 737-800",
                RegistrationNumber = "N123AA",
                Origin = "JFK",
                Destination = "LAX",
                ScheduledArrival = DateTime.UtcNow.AddHours(-2),
                ActualArrival = DateTime.UtcNow.AddHours(-1.5),
                ScheduledDeparture = DateTime.UtcNow.AddHours(1),
                ActualDeparture = null,
                Status = FlightStatus.AtGate,
                Gate = "A12",
                ParkingPosition = "A12-P1"
            };

            var flight2 = new Flight
            {
                Id = 2,
                FlightNumber = "DL205",
                AircraftType = "Airbus A320",
                RegistrationNumber = "N456DL",
                Origin = "ATL",
                Destination = "ORD",
                ScheduledArrival = DateTime.UtcNow.AddHours(-1),
                ActualArrival = DateTime.UtcNow.AddHours(-0.5),
                ScheduledDeparture = DateTime.UtcNow.AddHours(2),
                ActualDeparture = null,
                Status = FlightStatus.DisembarkingPassengers,
                Gate = "B5",
                ParkingPosition = "B5-P2"
            };

            var flight3 = new Flight
            {
                Id = 3,
                FlightNumber = "UA789",
                AircraftType = "Boeing 777-300ER",
                RegistrationNumber = "N789UA",
                Origin = "SFO",
                Destination = "LHR",
                ScheduledArrival = DateTime.UtcNow.AddHours(-3),
                ActualArrival = DateTime.UtcNow.AddHours(-2.5),
                ScheduledDeparture = DateTime.UtcNow.AddHours(2.5),
                ActualDeparture = null,
                Status = FlightStatus.BoardingPassengers,
                Gate = "C22",
                ParkingPosition = "C22-P3"
            };

            var flight4 = new Flight
            {
                Id = 4,
                FlightNumber = "SW456",
                AircraftType = "Boeing 737-700",
                RegistrationNumber = "N321SW",
                Origin = "DEN",
                Destination = "PHX",
                ScheduledArrival = DateTime.UtcNow.AddHours(-4),
                ActualArrival = DateTime.UtcNow.AddHours(-3.5),
                ScheduledDeparture = DateTime.UtcNow.AddHours(0.5),
                ActualDeparture = null,
                Status = FlightStatus.PreparingForDeparture,
                Gate = "D8",
                ParkingPosition = "D8-P4"
            };

            var flight5 = new Flight
            {
                Id = 5,
                FlightNumber = "BA112",
                AircraftType = "Airbus A350-1000",
                RegistrationNumber = "G-XWBA",
                Origin = "LHR",
                Destination = "JFK",
                ScheduledArrival = DateTime.UtcNow.AddMinutes(-30),
                ActualArrival = DateTime.UtcNow.AddMinutes(-20),
                ScheduledDeparture = DateTime.UtcNow.AddHours(8),
                ActualDeparture = null,
                Status = FlightStatus.TaxiingToGate,
                Gate = "E15",
                ParkingPosition = "E15-P5"
            };

            // Task Assignments
            var taskAssignments = new List<TaskAssignment>
            {
                // Flight 1 (AtGate) tasks - some completed
                new TaskAssignment
                {
                    Id = 1,
                    FlightId = 1,
                    GroundTeamId = 2, // Baggage
                    TaskType = TaskType.BaggageUnloading,
                    Status = TaskStatusEnum.Completed,
                    StartedAt = DateTime.UtcNow.AddHours(-1.3),
                    CompletedAt = DateTime.UtcNow.AddHours(-0.8),
                    Notes = "Unloaded 150 bags successfully"
                },
                new TaskAssignment
                {
                    Id = 2,
                    FlightId = 1,
                    GroundTeamId = 3, // Cleaning
                    TaskType = TaskType.CabinCleaning,
                    Status = TaskStatusEnum.Completed,
                    StartedAt = DateTime.UtcNow.AddHours(-1.2),
                    CompletedAt = DateTime.UtcNow.AddHours(-0.5),
                    Notes = "Cabin cleaned and restocked"
                },
                new TaskAssignment
                {
                    Id = 3,
                    FlightId = 1,
                    GroundTeamId = 4, // Catering
                    TaskType = TaskType.CateringService,
                    Status = TaskStatusEnum.InProgress,
                    StartedAt = DateTime.UtcNow.AddHours(-0.3),
                    CompletedAt = null,
                    Notes = "Loading meals for return flight"
                },
                new TaskAssignment
                {
                    Id = 4,
                    FlightId = 1,
                    GroundTeamId = 1, // Fuel
                    TaskType = TaskType.Refueling,
                    Status = TaskStatusEnum.Pending,
                    StartedAt = null,
                    CompletedAt = null,
                    Notes = null
                },
                new TaskAssignment
                {
                    Id = 5,
                    FlightId = 1,
                    GroundTeamId = 2, // Baggage
                    TaskType = TaskType.BaggageLoading,
                    Status = TaskStatusEnum.Pending,
                    StartedAt = null,
                    CompletedAt = null,
                    Notes = null
                },

                // Flight 2 (Disembarking) tasks
                new TaskAssignment
                {
                    Id = 6,
                    FlightId = 2,
                    GroundTeamId = 7, // Water & Waste
                    TaskType = TaskType.WasteRemoval,
                    Status = TaskStatusEnum.InProgress,
                    StartedAt = DateTime.UtcNow.AddHours(-0.4),
                    CompletedAt = null,
                    Notes = "Waste removal in progress"
                },
                new TaskAssignment
                {
                    Id = 7,
                    FlightId = 2,
                    GroundTeamId = 2, // Baggage
                    TaskType = TaskType.BaggageUnloading,
                    Status = TaskStatusEnum.Accepted,
                    StartedAt = null,
                    CompletedAt = null,
                    Notes = "Team en route to gate"
                },
                new TaskAssignment
                {
                    Id = 8,
                    FlightId = 2,
                    GroundTeamId = 8, // GPU
                    TaskType = TaskType.GroundPowerConnection,
                    Status = TaskStatusEnum.Completed,
                    StartedAt = DateTime.UtcNow.AddHours(-0.5),
                    CompletedAt = DateTime.UtcNow.AddHours(-0.4),
                    Notes = "GPU connected and operational"
                },

                // Flight 3 (Boarding) - almost ready
                new TaskAssignment
                {
                    Id = 9,
                    FlightId = 3,
                    GroundTeamId = 1, // Fuel
                    TaskType = TaskType.Refueling,
                    Status = TaskStatusEnum.Completed,
                    StartedAt = DateTime.UtcNow.AddHours(-2),
                    CompletedAt = DateTime.UtcNow.AddHours(-1.2),
                    Notes = "Topped up to 85% capacity"
                },
                new TaskAssignment
                {
                    Id = 10,
                    FlightId = 3,
                    GroundTeamId = 2, // Baggage
                    TaskType = TaskType.BaggageLoading,
                    Status = TaskStatusEnum.Completed,
                    StartedAt = DateTime.UtcNow.AddHours(-1.5),
                    CompletedAt = DateTime.UtcNow.AddHours(-0.8),
                    Notes = "280 bags loaded"
                },
                new TaskAssignment
                {
                    Id = 11,
                    FlightId = 3,
                    GroundTeamId = 5, // Maintenance
                    TaskType = TaskType.PreFlightCheck,
                    Status = TaskStatusEnum.InProgress,
                    StartedAt = DateTime.UtcNow.AddHours(-0.5),
                    CompletedAt = null,
                    Notes = "Final checks underway"
                },
                new TaskAssignment
                {
                    Id = 12,
                    FlightId = 3,
                    GroundTeamId = 4, // Catering
                    TaskType = TaskType.CateringService,
                    Status = TaskStatusEnum.Completed,
                    StartedAt = DateTime.UtcNow.AddHours(-2.2),
                    CompletedAt = DateTime.UtcNow.AddHours(-1.5),
                    Notes = "Full catering load complete"
                },

                // Flight 4 (PreparingForDeparture) - urgent tasks
                new TaskAssignment
                {
                    Id = 13,
                    FlightId = 4,
                    GroundTeamId = 6, // Pushback
                    TaskType = TaskType.PushbackOperation,
                    Status = TaskStatusEnum.Accepted,
                    StartedAt = null,
                    CompletedAt = null,
                    Notes = "Tug positioned and ready"
                },
                new TaskAssignment
                {
                    Id = 14,
                    FlightId = 4,
                    GroundTeamId = 8, // GPU
                    TaskType = TaskType.GroundPowerDisconnection,
                    Status = TaskStatusEnum.Pending,
                    StartedAt = null,
                    CompletedAt = null,
                    Notes = "Awaiting pushback clearance"
                },
                new TaskAssignment
                {
                    Id = 15,
                    FlightId = 4,
                    GroundTeamId = 7, // Water & Waste
                    TaskType = TaskType.WaterServicing,
                    Status = TaskStatusEnum.Completed,
                    StartedAt = DateTime.UtcNow.AddHours(-3.5),
                    CompletedAt = DateTime.UtcNow.AddHours(-3),
                    Notes = "Fresh water tanks full"
                },

                // Flight 5 (TaxiingToGate) - new arrival
                new TaskAssignment
                {
                    Id = 16,
                    FlightId = 5,
                    GroundTeamId = 8, // GPU
                    TaskType = TaskType.GroundPowerConnection,
                    Status = TaskStatusEnum.Pending,
                    StartedAt = null,
                    CompletedAt = null,
                    Notes = "Standby for aircraft arrival"
                },
                new TaskAssignment
                {
                    Id = 17,
                    FlightId = 5,
                    GroundTeamId = 2, // Baggage
                    TaskType = TaskType.BaggageUnloading,
                    Status = TaskStatusEnum.Pending,
                    StartedAt = null,
                    CompletedAt = null,
                    Notes = "Equipment staged at gate"
                },
                new TaskAssignment
                {
                    Id = 18,
                    FlightId = 5,
                    GroundTeamId = 3, // Cleaning
                    TaskType = TaskType.CabinCleaning,
                    Status = TaskStatusEnum.Pending,
                    StartedAt = null,
                    CompletedAt = null,
                    Notes = "Cleaning crew on standby"
                }
            };

            // Apply seed data
            modelBuilder.Entity<ApplicationUser>().HasData(
                adminUser, supervisor1, supervisor2,
                fuelUser, baggageUser, cleaningUser, cateringUser,
                maintenanceUser, pushbackUser, waterWasteUser, gpuUser
            );

            modelBuilder.Entity<GroundTeam>().HasData(
                fuelTeam, baggageTeam, cleaningTeam, cateringTeam,
                maintenanceTeam, pushbackTeam, waterWasteTeam, gpuTeam
            );

            modelBuilder.Entity<Flight>().HasData(flight1, flight2, flight3, flight4, flight5);
            modelBuilder.Entity<TaskAssignment>().HasData(taskAssignments);
        }
    }
}
