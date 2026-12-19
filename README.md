# Hệ thống Quản lý Cho thuê Board Game (Board Game Cafe)

Ứng dụng Desktop C# Windows Forms (.NET 10) theo kiến trúc 3 lớp (**DAL – BUS – GUI**), sử dụng **Entity Framework Core (Code First)** với **MySQL** và mẫu thiết kế **Repository + Unit of Work + Dependency Injection (DI)**.

## Chạy thử giao diện DiceHub

GUI hiện dùng dữ liệu mẫu trong bộ nhớ và không cần MySQL. Mở **QuanLyBoardGame.slnx** trong Visual Studio, chọn **GUI** làm dự án khởi động rồi nhấn **F5**. Bạn cũng có thể dùng .NET 10 SDK trên Windows để chạy từ thư mục solution.

~~~powershell
dotnet run --project GUI
~~~

Nhập mã nhân viên `NV01` và mật khẩu `admin` rồi chọn **Đăng nhập**. Có thể thử thêm trò chơi, lập phiếu nhập để tạo hộp, đăng ký hội viên, lập phiếu thuê và nhận trả game. Trong mục **Báo cáo**, nút **Xuất CSV** lưu toàn bộ kết quả đang lọc, kể cả các trang sau.

Dữ liệu được giữ khi đăng xuất và đặt lại khi thoát hẳn ứng dụng. Tệp CSV đã xuất vẫn còn trên máy. Phần cấu hình MySQL dưới đây dành cho tầng DAL khi phát triển tiếp.

## Chỉnh giao diện bằng kéo thả trong Visual Studio 2026

1. Mở `QuanLyBoardGame.slnx`. Nếu ứng dụng đang chạy trong Visual Studio, nhấn **Shift+F5** để dừng. Khi được hỏi về tệp thay đổi ngoài IDE, tải lại phiên bản trên đĩa sau khi đã giữ lại mọi thay đổi riêng của bạn.
2. Nhấp phải dự án **GUI**, chọn **Set as Startup Project**, rồi chọn **Build → Rebuild Solution**. Bước biên dịch giúp Designer nạp các control tự vẽ.
3. Trong **Solution Explorer**, nhấp phải tệp `.cs` của màn hình và chọn **View Designer** hoặc nhấn **Shift+F7**. Kéo control từ **Toolbox** (Ctrl+Alt+X), nhấn **F4** để sửa thuộc tính, sau đó nhấn **Ctrl+S** rồi **F5** để chạy thử.

| Muốn chỉnh | Tệp trong GUI |
| --- | --- |
| Đăng nhập | `LoginForm.cs` |
| Menu và khung chính | `MainForm.cs` |
| Trang tổng quan | `Views/DashboardView.cs` |
| Thuê trả, hội viên | `Views/RentalsView.cs`, `Views/MembersView.cs` |
| Tựa game, hộp game, thể loại, phiếu nhập | `Views/GamesView.cs`, `Views/BoxesView.cs`, `Views/CategoriesView.cs`, `Views/ImportsView.cs` |
| Thống kê và quá hạn | `Views/TopView.cs`, `Views/OverdueView.cs` |
| Hộp thoại nhập liệu, chi tiết và xác nhận | Các tệp `*Form.cs` trong `Dialogs` |

Để di chuyển cả ô nhập và viền bo góc, chọn panel bao ngoài có tên bắt đầu bằng `frame` trong **Document Outline**. Chọn ô bên trong để chỉnh chữ gợi ý và phông chữ. Hình minh họa và biểu đồ được vẽ trong control riêng. Bạn có thể kéo hoặc đổi kích thước từng khối. Các giá trị động như tên nhân viên, số hộp và hàng dữ liệu được cập nhật khi chạy.

Visual Studio ghi bố cục vào `.Designer.cs` và tài nguyên vào `.resx`. Phần xử lý sự kiện và dữ liệu nằm trong tệp `.cs` tương ứng. Nếu muốn thay đổi chữ hiển thị, sửa **Text** và giữ nguyên **(Name)** để các đoạn mã đang tham chiếu đến control tiếp tục hoạt động.

## 1. Cấu trúc Solution (`QuanLyBoardGame.slnx`)
- **`DAL`** *(Class Library – .NET 10)*: Chứa 7 Entities, DTOs thống kê/báo cáo, `BoardGameContext` (EF Core Code First + Seed Data), Migrations, 7 Repositories + `IUnitOfWork` (hỗ trợ Transaction), và `DependencyInjection.cs`.
- **`BUS`** *(Class Library – .NET 10)*: Tầng nghiệp vụ (Validation, quy tắc tối đa 3 hộp/7–14 ngày, Transaction...).
- **`GUI`** *(Windows Forms App – .NET 10 Windows)*: Giao diện người dùng + `App.config` lưu chuỗi kết nối + `Program.cs` cấu hình DI Container.

## 2. Cấu hình CSDL (MySQL)
Chỉnh chuỗi kết nối `BoardGameDB` trong `GUI/App.config` phù hợp với máy cá nhân, sau đó chạy lệnh cập nhật CSDL:
```bash
dotnet ef database update --project DAL --startup-project GUI
```

## 3. Tài khoản đăng nhập mẫu (Seed Data)
- `NV01` / `admin`
- `NV02` / `123`

## 4. Hướng dẫn dùng DAL cho tầng BUS (qua Dependency Injection)
Trong các Service của tầng `BUS`, chỉ cần inject `IUnitOfWork` (hoặc từng `I...Repository`) qua constructor:
```csharp
public class RentalService
{
    private readonly IUnitOfWork _unitOfWork;

    public RentalService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public void CreateRental(...)
    {
        _unitOfWork.BeginTransaction();
        try
        {
            // Kiểm tra nghiệp vụ & cập nhật dữ liệu
            _unitOfWork.RentalTickets.Add(ticket);
            _unitOfWork.GameBoxes.Update(box);
            _unitOfWork.CommitTransaction();
        }
        catch
        {
            _unitOfWork.RollbackTransaction();
            throw;
        }
    }
}
```
