global using BUS.Interfaces;
global using DAL.Entities;
global using static BUS.Constants.BusinessConstants;
global using static GUI.Ui;
using System.Globalization;
using BUS;
using DAL;
using DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GUI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("vi-VN");

        using var services = Configure();

        // Tự động áp dụng Migration Code First để đảm bảo CSDL MySQL luôn sẵn sàng
        try
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BoardGameContext>();
            db.Database.Migrate();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể kết nối CSDL MySQL.\nHãy kiểm tra dịch vụ MySQL và chuỗi kết nối trong GUI/App.config.\n\nChi tiết: {ex.Message}",
                "Lỗi kết nối CSDL",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        using var login = new LoginForm(services.GetRequiredService<IStaffService>());
        login.SignedIn += staff =>
        {
            login.Hide();
            using var sessionScope = services.CreateScope();
            var cafe = sessionScope.ServiceProvider.GetRequiredService<Cafe>();
            using var main = new MainForm(cafe, staff);
            main.ShowDialog();
            if (main.SignedOut) login.ResetLogin();
            else login.Close();
        };
        Application.Run(login);
    }

    internal static ServiceProvider Configure()
    {
        var services = new ServiceCollection();

        // Đăng ký tầng DAL (EF Core Code First + MySQL + Repositories + UnitOfWork)
        services.AddDataAccessLayer();

        // Đăng ký tầng BUS (Các Service nghiệp vụ + Transaction + Validation)
        services.AddBusinessLayer();

        // Gom các Service để truyền vào MainForm qua DI
        services.AddScoped<Cafe>();

        return services.BuildServiceProvider();
    }
}

internal sealed record Cafe(
    IGameCategoryService Categories,
    IBoardGameService Games,
    IGameBoxService Boxes,
    IMemberService Members,
    IImportTicketService Imports,
    IRentalService Rentals,
    IReportService Reports);
