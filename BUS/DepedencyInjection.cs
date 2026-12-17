using BUS.Interfaces;
using BUS.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BUS
{
    /// <summary>
    /// Cấu hình Dependency Injection (DI) cho toàn bộ tầng Business Logic Layer (BUS)
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
        {
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<IGameCategoryService, GameCategoryService>();
            services.AddScoped<IBoardGameService, BoardGameService>();
            services.AddScoped<IGameBoxService, GameBoxService>();
            services.AddScoped<IImportTicketService, ImportTicketService>();
            services.AddScoped<IMemberService, MemberService>();
            services.AddScoped<IRentalService, RentalService>();
            services.AddScoped<IReportService, ReportService>();

            return services;
        }
    }
}