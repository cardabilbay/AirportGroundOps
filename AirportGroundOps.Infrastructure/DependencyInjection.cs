using Microsoft.Extensions.DependencyInjection;
using AirportGroundOps.Infrastructure.Repositories;
using AirportGroundOps.Infrastructure.Services;

namespace AirportGroundOps.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Repositories
            services.AddScoped<FlightRepository>();
            services.AddScoped<GroundTeamRepository>();
            services.AddScoped<TaskAssignmentRepository>();

            // Services
            services.AddScoped<JwtService>();
            services.AddScoped<RefreshTokenService>();
            services.AddScoped<FlightService>();
            services.AddScoped<GroundTeamService>();
            services.AddScoped<TaskAssignmentService>();

            return services;
        }
    }
}
