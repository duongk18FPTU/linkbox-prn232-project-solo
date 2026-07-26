# LinkBox

LinkBox là ứng dụng quản lý, phân loại và chia sẻ liên kết đa nền tảng dành cho người dùng đã đăng nhập. Ứng dụng tập trung các liên kết từ YouTube, TikTok, Facebook, Instagram, GitHub và website khác vào một thư viện có thể tìm kiếm, gắn danh mục, gắn tag và chia sẻ có kiểm soát.

## Chức năng

- Đăng ký, đăng nhập bằng tài khoản nội bộ hoặc Google; Web API xác thực bằng JWT.
- Quản lý link cá nhân với tìm kiếm, lọc, phân trang, danh mục, tag và chế độ `Private`/`Public`.
- Tự nhận diện nền tảng, chuẩn hóa URL và lấy thumbnail YouTube.
- Xem nhanh YouTube/TikTok qua embed URL được tạo từ allowlist.
- Khám phá link công khai, like/unlike idempotent và clone về thư viện riêng.
- Tạo Shared Box, mời thành viên và cùng đóng góp link.
- Dashboard thống kê cá nhân và thống kê cộng đồng dạng aggregate.
- Bookmarklet chuyển URL đang xem sang luồng tạo link của LinkBox.

## Kiến trúc

```text
BusinessObjects <- DataAccess <- Repositories <- Services <- WebAPI
       ^
       |
RazorPagesClient dùng DTO chung và gọi WebAPI qua HttpClient
```

| Project | Trách nhiệm |
|---|---|
| `LinkBox.BusinessObjects` | Entity, enum, DTO và validation dùng chung |
| `LinkBox.DataAccess` | `LinkBoxDbContext`, DAO, EF Core configuration và migrations |
| `LinkBox.Repositories` | Abstraction truy cập dữ liệu |
| `LinkBox.Services` | Business rule, authorization theo owner/member và xử lý domain |
| `LinkBoxWebAPI` | REST controller, JWT, CORS, rate limit, Swagger và middleware |
| `LinkBoxRazorPagesClient` | Giao diện Razor Pages, cookie phiên và HTTP client gọi API |
| `LinkBox.Tests` | Unit test, controller test, data-access test và security regression test |

Razor Pages Client không truy cập `LinkBoxDbContext` trực tiếp. Với dữ liệu cá nhân, API lấy `UserId` từ JWT đã xác thực thay vì nhận `UserId` từ request.

## Công nghệ

- .NET 8, ASP.NET Core Web API và Razor Pages
- Entity Framework Core 8.0.11, SQL Server, Code First
- JWT Bearer, ASP.NET Core Identity `PasswordHasher`, Google OAuth 2.0
- Swagger/OpenAPI
- xUnit, NSubstitute và SQLite in-memory cho kiểm thử

## Chạy nhanh

Yêu cầu máy đã cài .NET 8 SDK và SQL Server. Từ thư mục `LinkBox`:

```powershell
dotnet restore .\LinkBox.sln
dotnet tool restore

# Cấu hình secret theo docs/Development-Setup.md trước khi chạy lệnh này
dotnet tool run dotnet-ef database update `
    --project .\LinkBox.DataAccess `
    --startup-project .\LinkBoxWebAPI

dotnet build .\LinkBox.sln
dotnet test .\LinkBox.sln
```

Khởi động hai tiến trình ở hai terminal:

```powershell
dotnet run --project .\LinkBoxWebAPI --launch-profile https
```

```powershell
dotnet run --project .\LinkBoxRazorPagesClient --launch-profile https
```

Các địa chỉ development mặc định:

| Thành phần | URL |
|---|---|
| Razor Pages Client | `https://localhost:7065` |
| Web API | `https://localhost:7028` |
| Swagger UI | `https://localhost:7028/swagger` |
| Health check | `https://localhost:7028/api/Health` |

Secret thật không được lưu trong `appsettings.json`. Xem hướng dẫn đầy đủ để cấu hình connection string, JWT signing key, Google OAuth và xử lý xung đột cổng.

## Tài liệu

- [Hướng dẫn cài đặt](LinkBox/docs/Development-Setup.md)
- [Sơ đồ ERD](LinkBox/docs/ERD.md)
- [Tài liệu Web API](LinkBox/docs/API.md)
- [Báo cáo dự án](LinkBox/docs/Bao-Cao-Du-An.md)
- [Ý tưởng sản phẩm](LinkBox/docs/Y-Tuong-Du-An-LinkBox-Solo.md)
- [Kế hoạch phát triển](LinkBox/docs/Ke-Hoach-Phat-Trien-LinkBox.md)

## Bảo mật chính

- JWT kiểm tra issuer, audience, expiration, signature và không cho phép clock skew.
- Mật khẩu được băm; lỗi đăng nhập không tiết lộ tài khoản có tồn tại.
- Truy vấn owner/member được áp dụng ở server để ngăn IDOR và rò rỉ dữ liệu giữa user.
- URL chỉ chấp nhận `http`/`https`; iframe chỉ dùng host YouTube/TikTok trong allowlist.
- Cookie phiên và antiforgery cookie dùng `Secure`, `HttpOnly` khi phù hợp; form Razor áp dụng antiforgery validation.
- Auth và endpoint tương tác có rate limit; phản hồi `429` kèm `Retry-After`.
- JWT key và Google client secret phải đến từ User Secrets hoặc environment variables.

## Trạng thái và giấy phép

Các chức năng cốt lõi đã có luồng từ Razor Pages đến Web API và SQL Server. Production configuration/deployment vẫn là bước riêng trong kế hoạch phát triển.

Dự án được phát hành theo [MIT License](LICENSE).
