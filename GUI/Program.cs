using DAL;
using Microsoft.Extensions.DependencyInjection;

namespace GUI
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Cấu hình Dependency Injection (DI) Container
            var services = new ServiceCollection();

            // Đăng ký tầng Data Access Layer (DbContext, Repositories, UnitOfWork)
            services.AddDataAccessLayer();

            // TODO (Nhóm BUS): Đăng ký các Service của tầng BUS tại đây
            // services.AddBusinessLayer();

            // Đăng ký các Form của tầng GUI
            services.AddTransient<Form1>();

            ServiceProvider = services.BuildServiceProvider();

            var mainForm = ServiceProvider.GetRequiredService<Form1>();
            Application.Run(mainForm);
        }
    }
}
