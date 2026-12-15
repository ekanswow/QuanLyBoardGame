# Hệ thống Quản lý Cho thuê Board Game (Board Game Cafe)

Ứng dụng Desktop C# Windows Forms (.NET 10) theo kiến trúc 3 lớp (**DAL – BUS – GUI**), sử dụng **Entity Framework Core (Code First)** với **MySQL** và mẫu thiết kế **Repository + Unit of Work + Dependency Injection (DI)**.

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
