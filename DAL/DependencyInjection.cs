using DAL.Data;
using DAL.Repositories;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DAL
{
    /// <summary>
    /// Cấu hình Dependency Injection (DI) cho toàn bộ tầng Data Access Layer (DAL)
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, string? connectionString = null)
        {
            string connStr = string.IsNullOrWhiteSpace(connectionString)
                ? BoardGameContext.GetConnectionString()
                : connectionString;

            services.AddDbContext<BoardGameContext>(options =>
            {
                try
                {
                    var serverVersion = ServerVersion.AutoDetect(connStr);
                    options.UseMySql(connStr, serverVersion);
                }
                catch
                {
                    options.UseMySql(connStr, new MySqlServerVersion(new Version(8, 0, 36)));
                }
            });

            // Đăng ký các Repository theo Interface (Dependency Injection)
            services.AddScoped<IGameCategoryRepository, GameCategoryRepository>();
            services.AddScoped<IBoardGameRepository, BoardGameRepository>();
            services.AddScoped<IGameBoxRepository, GameBoxRepository>();
            services.AddScoped<IMemberRepository, MemberRepository>();
            services.AddScoped<IStaffRepository, StaffRepository>();
            services.AddScoped<IImportTicketRepository, ImportTicketRepository>();
            services.AddScoped<IRentalTicketRepository, RentalTicketRepository>();

            // Đăng ký UnitOfWork hỗ trợ Transaction cho tầng BUS
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
