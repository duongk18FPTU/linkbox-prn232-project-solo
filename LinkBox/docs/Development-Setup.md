# Hướng dẫn cài đặt và chạy LinkBox

Tài liệu này dành cho môi trường development trên Windows/PowerShell. Tất cả lệnh bên dưới, trừ bước clone, được chạy từ thư mục chứa `LinkBox.sln`:

```text
<repository>\LinkBox
```

Không lưu JWT key, Google client secret hoặc mật khẩu SQL Server trong Git.

## 1. Yêu cầu hệ thống

- Windows 10/11.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- SQL Server, SQL Server Express hoặc SQL Server Developer.
- Git.
- Visual Studio 2022, Rider hoặc VS Code là tùy chọn.
- Google Cloud project và OAuth 2.0 Client loại `Web application` nếu dùng Google Sign-In.

Kiểm tra SDK:

```powershell
dotnet --info
```

## 2. Lấy mã nguồn và restore

```powershell
git clone https://github.com/duongk18FPTU/linkbox-prn232-project-solo.git
Set-Location .\linkbox-prn232-project-solo\LinkBox
dotnet restore .\LinkBox.sln
dotnet tool restore
```

Nếu đã đổi tên thư mục clone, chuyển đến thư mục con chứa `LinkBox.sln` tương ứng.

## 3. Tin cậy HTTPS development certificate

Chạy một lần cho mỗi tài khoản Windows:

```powershell
dotnet dev-certs https --trust
dotnet dev-certs https --check
```

## 4. Cấu hình SQL Server

Connection string development mặc định trong Web API là:

```text
Server=localhost;Database=LinkBoxDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

Nếu SQL Server của bạn dùng cấu hình khác, lưu connection string bằng User Secrets. Sau khi chạy lệnh, dán toàn bộ connection string tại prompt `SQL Server connection string:` rồi nhấn Enter:

```powershell
$connectionString = Read-Host "SQL Server connection string"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" `
    $connectionString `
    --project .\LinkBoxWebAPI
Remove-Variable connectionString
```

Ví dụ cho LocalDB:

```text
Server=(localdb)\MSSQLLocalDB;Database=LinkBoxDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

## 5. Cấu hình JWT signing key

Web API từ chối khởi động nếu `Jwt:Key` thiếu hoặc ngắn hơn 32 byte. Tạo key ngẫu nhiên và lưu ngoài repository:

```powershell
$jwtBytes = New-Object byte[] 48
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($jwtBytes)
$rng.Dispose()
$jwtKey = [Convert]::ToBase64String($jwtBytes)

dotnet user-secrets set "Jwt:Key" $jwtKey `
    --project .\LinkBoxWebAPI

Remove-Variable jwtBytes, jwtKey, rng
```

Không chạy lệnh hiển thị danh sách User Secrets khi đang chia sẻ màn hình.

## 6. Cấu hình Google OAuth

Bỏ qua mục này nếu chỉ dùng đăng nhập bằng username/email. Nút Google chỉ được kích hoạt khi Razor Pages Client đọc được cả Client ID và Client Secret.

Trong Google Cloud Console:

1. Tạo OAuth 2.0 Client ID loại `Web application`.
2. Thêm Authorized redirect URI chính xác:

   ```text
   https://localhost:7065/signin-google
   ```

3. Nếu OAuth consent screen đang ở chế độ Testing, thêm tài khoản đăng nhập vào Test users.

Lưu Client ID. Chạy lệnh sau, dán Client ID tại prompt `Google Client ID:` rồi nhấn Enter:

```powershell
$googleClientId = Read-Host "Google Client ID"
dotnet user-secrets set "Google:ClientId" $googleClientId `
    --project .\LinkBoxRazorPagesClient
Remove-Variable googleClientId
```

Lưu Client Secret. Chạy khối lệnh sau, dán Client Secret tại prompt `Google Client Secret:` rồi nhấn Enter. PowerShell không hiển thị ký tự khi dán:

```powershell
$secureGoogleSecret = Read-Host "Google Client Secret" -AsSecureString
$secretPointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR(
    $secureGoogleSecret)

try {
    $googleClientSecret =
        [Runtime.InteropServices.Marshal]::PtrToStringBSTR($secretPointer)

    dotnet user-secrets set "Google:ClientSecret" $googleClientSecret `
        --project .\LinkBoxRazorPagesClient
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($secretPointer)
    Remove-Variable googleClientSecret, secureGoogleSecret, secretPointer `
        -ErrorAction SilentlyContinue
}
```

Client ID và Client Secret phải thuộc cùng một OAuth client còn hoạt động. Sau khi thay hoặc xóa credential trong Google Cloud, lưu lại cả hai giá trị tương ứng và khởi động lại Razor Pages Client.

## 7. Tạo/cập nhật database

Tool manifest của repository khóa `dotnet-ef` ở major version 8:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update `
    --project .\LinkBox.DataAccess `
    --startup-project .\LinkBoxWebAPI
```

Kiểm tra migration:

```powershell
dotnet tool run dotnet-ef migrations list `
    --project .\LinkBox.DataAccess `
    --startup-project .\LinkBoxWebAPI
```

Seed chỉ tạo dữ liệu nền phục vụ mô hình. Không giả định các hash seed có mật khẩu dùng được; hãy đăng ký tài khoản mới từ giao diện.

## 8. Build và test

```powershell
dotnet build .\LinkBox.sln
dotnet test .\LinkBox.sln
```

## 9. Khởi động ứng dụng

Terminal 1:

```powershell
dotnet run --project .\LinkBoxWebAPI --launch-profile https
```

Terminal 2:

```powershell
dotnet run --project .\LinkBoxRazorPagesClient --launch-profile https
```

Địa chỉ mặc định:

- API: `https://localhost:7028`
- Swagger: `https://localhost:7028/swagger`
- Health check: `https://localhost:7028/api/Health`
- Razor Pages Client: `https://localhost:7065`

Xác minh theo thứ tự:

1. `GET /api/Health` trả `200` và `database: "Healthy"`.
2. Mở Swagger và thử `POST /api/Auth/register`, `POST /api/Auth/login`.
3. Nhấn `Authorize`, nhập `Bearer <token>` rồi gọi endpoint có bảo vệ.
4. Mở Razor Pages Client, đăng ký/đăng nhập và tạo một link.

## 10. Xử lý lỗi thường gặp

### Cổng đã được sử dụng

Xác định process đang lắng nghe:

```powershell
Get-NetTCPConnection -LocalPort 7028,7065 -State Listen |
    Select-Object LocalAddress,LocalPort,OwningProcess
```

Tra cứu process bằng PID vừa nhận:

```powershell
Get-Process -Id <OwningProcess>
```

Thay `<OwningProcess>` bằng số PID thực tế. Chỉ dừng process nếu đã xác nhận đó là tiến trình LinkBox cũ:

```powershell
Stop-Process -Id <OwningProcess>
```

Không chạy nhiều instance cùng một launch profile. Dùng đúng lệnh có `--launch-profile https` để API và Client giữ các cổng ổn định; tránh truyền `--urls` tùy ý khiến cấu hình API base URL, CORS và Google redirect URI lệch nhau.

### API không khởi động vì `Jwt:Key`

Chạy lại mục 5 cho đúng project `.\LinkBoxWebAPI`, sau đó khởi động lại API.

### Google trả `401: invalid_client`

Kiểm tra:

- URL Google chứa Client ID thật, không phải `%24...` hoặc `${...}`.
- Client ID và Client Secret thuộc cùng một OAuth client chưa bị xóa.
- OAuth client có loại `Web application`.
- Redirect URI đúng tuyệt đối `https://localhost:7065/signin-google`.
- Razor Pages Client đã được khởi động lại sau khi thay secret.

Không ghi credential thật vào issue, log, ảnh chụp hoặc `appsettings.json`.

### Health check trả `503`

Kiểm tra SQL Server đang chạy, connection string trỏ đúng instance và tài khoản hiện tại có quyền tạo/đọc database `LinkBoxDb`. Chạy lại migration ở mục 7.

### Trình duyệt cảnh báo certificate

Chạy lại mục 3, đóng toàn bộ cửa sổ trình duyệt và khởi động lại hai project.

## 11. Cấu hình production

Production phải cấp cấu hình qua secret store hoặc environment variables của từng tiến trình. Tên biến dùng quy ước ASP.NET Core:

| Tiến trình | Biến bắt buộc/quan trọng |
|---|---|
| Web API | `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`, `Cors__AllowedOrigins__0` |
| Razor Client | `ApiSettings__BaseUrl`, `Google__ClientId`, `Google__ClientSecret` |

Ngoài ra phải:

- Dùng HTTPS certificate hợp lệ và URL public riêng cho API/Client.
- Cập nhật CORS origin theo URL Client thật.
- Thêm redirect URI production `/signin-google` vào đúng Google OAuth client.
- Chạy EF migration bằng tài khoản triển khai có quyền tối thiểu cần thiết.
- Không dùng connection string development hoặc secret trong repository.
