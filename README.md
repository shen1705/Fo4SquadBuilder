# FO4 Squad Builder

Ứng dụng web xây dựng và quản lý đội hình FC Online viết bằng **ASP.NET Core MVC (.NET 10)** và **Entity Framework Core Code First** trên **SQL Server**.

## Chức năng chính
- **Kiến trúc phân tầng (4 lớp) với Dependency Injection:**
  - `Controllers/` → `Services/` (Business Logic Layer) → `Repositories/` (Data Access Layer) → `Data/AppDbContext` (EF Core Code First).
- **Cơ sở dữ liệu Code First (5 bảng):**
  - Quan hệ nhiều–nhiều (`Team` ↔ `Player`) thông qua bảng trung gian `TeamPlayer` (`TeamId`, `PlayerId`, `AssignedPositionId`, `EnhancementLevel`, `IsStarter`).
  - Quan hệ một–nhiều: `Season` → `Player`, `Position` → `Player`, `Position` → `TeamPlayer`.
- **Xây dựng đội hình (`/Teams/Details/{id}`):**
  - Xếp tối đa 11 cầu thủ đá chính theo 4 tuyến (`FW`, `MF`, `DF`, `GK`) và tối đa 7 cầu thủ dự bị.
  - Tính tổng lương, OVR trung bình (cộng điểm theo mức thẻ `+1..+8`) và 6 chỉ số trung bình (`PAC`, `SHO`, `PAS`, `DRI`, `DEF`, `PHY`) trên nhóm đá chính.
  - Thêm, cập nhật vị trí/mức thẻ/vai trò và gỡ cầu thủ khỏi đội hình.
- **Quản lý cầu thủ (`/Players`) & mùa thẻ (`/Seasons`):**
  - Tìm kiếm theo tên, lọc theo mùa thẻ, vị trí, mức lương tối đa và sắp xếp.
  - Thêm, sửa, xóa và xem chi tiết cầu thủ kèm danh sách các đội hình đang sử dụng.
- **Tập dữ liệu mẫu:** Tự động áp dụng migration và nạp 5 mùa thẻ, 10 vị trí, 24 cầu thủ, 2 đội hình mẫu từ `Data/fo4_seed_data.json` ở lần khởi chạy đầu tiên.

## Yêu cầu môi trường
- .NET 10 SDK
- SQL Server / SQL Server Express (`.\SQLEXPRESS`)

## Cách chạy
1. Kiểm tra chuỗi kết nối `ConnectionStrings:DefaultConnection` trong `appsettings.json`.
2. Khởi chạy ứng dụng (CSDL và migration được tự động áp dụng khi khởi động, hoặc chạy thủ công `dotnet ef database update`):
   ```powershell
   dotnet run
   ```
3. Mở địa chỉ `http://localhost:<port>` hiển thị trên terminal.
