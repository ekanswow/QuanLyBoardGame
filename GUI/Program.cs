using System.Globalization;
using BUS;
using BUS.Interfaces;
using DAL;
using DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("vi-VN");

            // 1. Cấu hình Dependency Injection (DI) Container
            var services = new ServiceCollection();
            services.AddDataAccessLayer();   // Đăng ký DAL (DbContext, 7 Repositories, UnitOfWork)
            services.AddBusinessLayer();     // Đăng ký BUS (8 Services nghiệp vụ)

            using var provider = services.BuildServiceProvider();

            // 2. Tự động chạy Migration Code First cập nhật CSDL MySQL
            try
            {
                using var scope = provider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<BoardGameContext>();
                db.Database.Migrate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối CSDL MySQL.\nHãy kiểm tra MySQL và chuỗi kết nối trong GUI/App.config.\n\nChi tiết: " + ex.Message,
                    "Lỗi kết nối CSDL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // 3. Vòng lặp Đăng nhập -> Màn hình chính (cho phép Đăng xuất quay lại Đăng nhập)
            while (true)
            {
                using var loginScope = provider.CreateScope();
                var staffService = loginScope.ServiceProvider.GetRequiredService<IStaffService>();

                using var loginForm = new FormDangNhap(staffService);
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.CurrentStaff != null)
                {
                    using var mainScope = provider.CreateScope();
                    var mainForm = new FormMain(
                        loginForm.CurrentStaff,
                        mainScope.ServiceProvider.GetRequiredService<IGameCategoryService>(),
                        mainScope.ServiceProvider.GetRequiredService<IBoardGameService>(),
                        mainScope.ServiceProvider.GetRequiredService<IGameBoxService>(),
                        mainScope.ServiceProvider.GetRequiredService<IImportTicketService>(),
                        mainScope.ServiceProvider.GetRequiredService<IMemberService>(),
                        mainScope.ServiceProvider.GetRequiredService<IRentalService>(),
                        mainScope.ServiceProvider.GetRequiredService<IReportService>());

                    Application.Run(mainForm);

                    if (!mainForm.IsLoggedOut)
                        break;
                }
                else
                {
                    break;
                }
            }
        }
    }
}
