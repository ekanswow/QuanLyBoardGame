global using BUS.Interfaces;
global using DAL.Entities;
global using static BUS.Constants.BusinessConstants;
global using static GUI.Ui;
using System.Globalization;
using BUS;
using DAL.Repositories.Interfaces;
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
        using var login = new LoginForm(services.GetRequiredService<IStaffService>());
        login.SignedIn += staff =>
        {
            login.Hide();
            using var main = new MainForm(services.GetRequiredService<Cafe>(), staff);
            main.ShowDialog();
            if (main.SignedOut) login.ResetLogin();
            else login.Close();
        };
        Application.Run(login);
    }

    internal static ServiceProvider Configure()
    {
        var services = new ServiceCollection();
        // Một phiên cho một lần chạy thử. Không khởi tạo DbContext hoặc truy cập MySQL.
        services.AddSingleton<DemoStore>();
        services.AddSingleton<IUnitOfWork>(p => p.GetRequiredService<DemoStore>());
        services.AddBusinessLayer();
        services.AddScoped<Cafe>();
        return services.BuildServiceProvider();
    }
}

internal sealed record Cafe(IGameCategoryService Categories, IBoardGameService Games,
    IGameBoxService Boxes, IMemberService Members, IImportTicketService Imports,
    IRentalService Rentals, IReportService Reports, DemoStore Demo);
