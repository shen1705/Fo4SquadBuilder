# FO4 Squad Builder (ASP.NET Core MVC + EF Core Code First)

Ứng dụng web xây dựng đội hình FC Online (FIFA Online 4) sử dụng **ASP.NET Core MVC (.NET 10)** và **Entity Framework Core Code First** kết nối **SQL Server**.

## Tính năng chính
- **CSDL Code First (5 bảng, chuẩn 3NF):**
  - Quan hệ **M–N tường minh**: `Team` ↔ `Player` qua bảng trung gian `TeamPlayer` (`TeamId`, `PlayerId`, `AssignedPositionId`, `EnhancementLevel`, `IsStarter`).
  - Quan hệ **1–N**: `Season` → `Player`, `Position` → `Player` (`MainPositionId`), `Position` → `TeamPlayer` (`AssignedPositionId`).
- **Squad Builder (`/Teams/Details/{id}`):**
  - Xếp cầu thủ vào 4 tuyến (`FW`, `MF`, `DF`, `GK`) cho 11 cầu thủ đá chính và tối đa 7 cầu thủ dự bị.
  - Tự động tính **Tổng lương / Quỹ lương tối đa (315)**, **OVR trung bình** (có cộng bonus mức thẻ `+1..+8`), và **6 chỉ số trung bình** (`PAC, SHO, PAS, DRI, DEF, PHY`) chỉ trên nhóm đá chính.
  - Thêm, cập nhật vị trí/mức thẻ/vai trò (Chính ↔ Dự bị), gỡ cầu thủ khỏi đội hình kèm kiểm tra ràng buộc nghiệp vụ.
- **Quản lý Cầu thủ (`/Players`) & Mùa thẻ (`/Seasons`):**
  - Tìm kiếm theo tên, lọc theo mùa thẻ / vị trí / lương tối đa, sắp xếp LINQ.
  - CRUD đầy đủ kèm Validation (`DataAnnotations` + `ModelState.IsValid`) và chống xóa mùa thẻ đang có cầu thủ tham chiếu.
  - Xem chi tiết cầu thủ hiển thị 6 chỉ số progress bar và danh sách các đội hình đang sử dụng (chiều ngược M–N).
- **Seed Data tự động:** Tự động migrate và nạp 5 mùa thẻ, 10 vị trí, 24 cầu thủ và 2 đội hình mẫu từ `Data/fo4_seed_data.json` khi khởi chạy lần đầu.

## Yêu cầu môi trường
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- SQL Server / SQL Server Express (`.\SQLEXPRESS`)

## Hướng dẫn chạy
1. Cập nhật chuỗi kết nối `ConnectionStrings:DefaultConnection` trong `appsettings.json` nếu SQL Server trên máy không phải `.\SQLEXPRESS`.
2. Áp dụng Migration (tùy chọn — app cũng tự chạy `Database.MigrateAsync()` khi khởi động):
   ```powershell
   dotnet ef database update
   ```
3. Chạy ứng dụng:
   ```powershell
   dotnet run
   ```
4. Truy cập trình duyệt theo địa chỉ hiển thị trên console (vd: `http://localhost:5xxx`).
