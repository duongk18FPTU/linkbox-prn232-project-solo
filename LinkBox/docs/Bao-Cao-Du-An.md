# Báo cáo kỹ thuật dự án LinkBox

## 1. Thông tin chung

| Mục | Nội dung |
|---|---|
| Tên đề tài | LinkBox — hệ thống tổng hợp, quản lý và chia sẻ liên kết đa nền tảng |
| Loại dự án | Đồ án cá nhân PRN232 |
| Nền tảng | ASP.NET Core .NET 8 |
| Backend | ASP.NET Core Web API |
| Frontend | ASP.NET Core Razor Pages |
| Dữ liệu | Entity Framework Core Code First, SQL Server |
| Xác thực | JWT Bearer; đăng nhập nội bộ và Google OAuth 2.0 |
| Ngày cập nhật báo cáo | 26/07/2026 |

## 2. Bài toán

Người dùng thường lưu nội dung rải rác trên YouTube, TikTok, Facebook, Instagram, GitHub và nhiều website khác. Khi cần tìm lại, họ phải nhớ nội dung nằm ở nền tảng nào và đã lưu bằng công cụ nào.

LinkBox giải quyết bài toán này bằng một thư viện liên kết tập trung. Mỗi người dùng có vùng dữ liệu riêng, có thể phân loại bằng category/tag, chọn chia sẻ công khai, khám phá nội dung cộng đồng hoặc cộng tác trong Shared Box.

## 3. Mục tiêu và phạm vi

### Mục tiêu chức năng

- Quản lý tài khoản và phiên đăng nhập an toàn.
- CRUD link cá nhân với phân trang, tìm kiếm và bộ lọc.
- Tự nhận diện platform và thumbnail từ URL.
- Xem nhanh nội dung được hỗ trợ mà không đưa raw URL vào iframe.
- Chia sẻ link công khai, like/unlike và clone.
- Cộng tác qua Shared Box.
- Thống kê dữ liệu cá nhân/cộng đồng.
- Rút ngắn thao tác lưu link bằng bookmarklet.

### Phạm vi kỹ thuật

- Một Web API làm ranh giới bảo mật và nguồn dữ liệu duy nhất cho client.
- Razor Pages Client chỉ gọi HTTP API, không truy cập database trực tiếp.
- SQL Server quản lý chín bảng nghiệp vụ bằng EF Core migrations.
- Các danh sách có khả năng tăng trưởng dùng pagination.
- Secret development dùng .NET User Secrets; production dùng secret store hoặc environment variables.

Production deployment và smoke test trên hạ tầng public nằm ngoài phạm vi báo cáo hoàn thành hiện tại và vẫn được theo dõi riêng trong kế hoạch.

## 4. Kiến trúc hệ thống

```text
Razor Pages Client
        |
        | HTTPS + JSON, JWT trong request API
        v
Web API Controllers
        |
        v
Services (business rule, authorization)
        |
        v
Repositories (data abstraction)
        |
        v
DataAccess / DAO / EF Core
        |
        v
SQL Server
```

Hướng phụ thuộc mã nguồn:

```text
BusinessObjects <- DataAccess <- Repositories <- Services <- WebAPI
```

`RazorPagesClient` tham chiếu `BusinessObjects` để dùng DTO chung và giao tiếp với Web API qua `HttpClient`.

### Trách nhiệm từng layer

| Layer | Trách nhiệm |
|---|---|
| BusinessObjects | Entity, enum, DTO, validation attribute; không phụ thuộc UI/infrastructure |
| DataAccess | `LinkBoxDbContext`, EF mapping, DAO và migration |
| Repositories | Bao bọc query/mutation và biểu diễn phạm vi dữ liệu |
| Services | Business rule, normalize dữ liệu, authorization owner/member |
| WebAPI | Lấy identity từ claims, model validation, status code và response envelope |
| RazorPagesClient | Form/UI, cookie authentication, antiforgery và gọi API |

## 5. Thiết kế dữ liệu

Hệ thống có chín bảng:

1. `Users`
2. `Categories`
3. `Links`
4. `Tags`
5. `LinkTags`
6. `Likes`
7. `SharedBoxes`
8. `SharedBoxMembers`
9. `SharedBoxLinks`

Các quyết định chính:

- Email và username unique.
- Category unique theo `(UserId, Name)`.
- Tag dùng chung toàn hệ thống và unique theo tên đã chuẩn hóa.
- Like unique theo `(UserId, LinkId)` để hỗ trợ idempotency.
- Membership và link trong Shared Box có composite unique index tương ứng.
- Xóa category giữ link; xóa quan hệ Shared Box giữ link cá nhân.
- Các quan hệ `NoAction` tránh multiple cascade paths trên SQL Server.

Xem [ERD và delete behavior](ERD.md) để biết đầy đủ field, cardinality và constraint.

## 6. Các chức năng đã triển khai

### 6.1. Xác thực và tài khoản

- Đăng ký với username/email unique và password policy.
- Băm mật khẩu bằng `PasswordHasher<User>`.
- Đăng nhập bằng username hoặc email, trả JWT có user id, email, username và role.
- JWT kiểm tra signature, issuer, audience, expiration với `ClockSkew = 0`.
- Google OAuth thực hiện ở Razor Client; API xác minh access token với Google trước khi find-or-create user.
- Razor Client lưu phiên bằng secure, HTTP-only authentication cookie.

### 6.2. Category, Tag và Link

- Category CRUD giới hạn theo owner.
- Xóa category đặt `CategoryId` của link về `null`.
- Tag được normalize và get-or-create.
- Link CRUD giới hạn theo owner; server nhận user id từ JWT.
- URL chỉ chấp nhận HTTP/HTTPS và được chuẩn hóa trước khi so trùng.
- Server nhận diện YouTube, TikTok, Facebook, Instagram, GitHub hoặc Other.
- Thumbnail YouTube được tạo từ video ID hợp lệ.
- List hỗ trợ page, keyword, category, tag, platform, visibility và sort.

### 6.3. Embed Engine

- YouTube dùng `youtube-nocookie.com`.
- TikTok dùng player URL từ post ID đã parse.
- Chỉ embed URL HTTPS có host trong allowlist.
- Link không hỗ trợ trả fallback thay vì render URL trực tiếp.
- Quyền truy cập link được kiểm tra trước khi tạo preview.

### 6.4. Discover

- Chỉ link `Public` xuất hiện trong Discover.
- Like/unlike idempotent nhờ business rule và unique index.
- Clone tạo link độc lập, sao chép tag và mặc định `Private`.
- URL trùng trong thư viện người clone bị từ chối.

### 6.5. Shared Box

- Owner tạo, sửa, xóa box và quản lý thành viên.
- Owner/member đọc box và thêm link thuộc thư viện của chính họ.
- Owner xóa mọi link khỏi box; member chỉ xóa link do mình đóng góp.
- Member có thể rời box; owner không thể rời box của chính mình.
- Mọi thao tác chỉ xóa quan hệ chia sẻ, không xóa link cá nhân gốc.

### 6.6. Dashboard và Bookmarklet

- Dashboard cá nhân tổng hợp link/category/shared box/public link/like theo JWT user.
- Dashboard community chỉ trả aggregate, không lộ dữ liệu riêng.
- Bookmarklet chuyển URL hiện tại về trang tạo link.
- API capture xác thực URL và kiểm tra URL đã tồn tại trong thư viện hay chưa.
- Mã bookmarklet không chứa JWT.

## 7. Giao diện

Razor Pages triển khai các màn hình:

- Login, Register, Google Sign-In, Logout và Access Denied.
- My Links, Create/Edit Link và Categories.
- Discover list/detail và quick embed preview.
- Shared Box list/detail.
- Dashboard.
- Bookmarklet setup.

Giao diện sử dụng Dark Tech UI nhất quán, hỗ trợ desktop/mobile, keyboard focus, reduced motion và các trạng thái empty/error/submitting phù hợp với từng form/list.

## 8. Bảo mật

| Rủi ro | Biện pháp |
|---|---|
| IDOR/rò dữ liệu | Không nhận `UserId` cho dữ liệu cá nhân; lấy claim từ JWT và query theo owner/member |
| Lộ mật khẩu | Băm bằng API chuẩn; không log hoặc lưu password thô |
| User enumeration | Login sai dùng một thông báo chung |
| JWT giả/hết hạn | Validate issuer, audience, lifetime, signature; clock skew bằng 0 |
| XSS/embed độc hại | Validate HTTP/HTTPS; parse ID; allowlist embed host |
| CSRF | Auto-validate antiforgery token trên Razor Pages mutation |
| Open redirect | Chỉ chấp nhận local return URL |
| Cookie theft | Cookie `Secure`, `HttpOnly`, `SameSite` và prefix `__Host-` |
| Brute force/spam | Rate limit riêng cho Auth và interaction |
| Lộ secret | User Secrets/environment variables; secret không nằm trong appsettings |
| Rò lỗi nội bộ | Global exception middleware trả lỗi chuẩn, log server kèm trace id |

Quy ước phân quyền:

- Thiếu/sai token: `401`.
- Có identity nhưng vi phạm quyền hành động rõ ràng: `403`.
- Tài nguyên không thuộc phạm vi được biết: `404` để hạn chế enumeration.

## 9. API

API được chia theo controller:

- Auth
- Category
- Tag
- Link
- Embed
- Discover
- SharedBox
- Dashboard
- Bookmarklet
- Health

Swagger cung cấp schema tương tác ở môi trường Development. Tài liệu [Web API](API.md) ghi route, request, filter, response, enum, status code, authorization và rate limit.

## 10. Kiểm thử và kết quả xác minh

Test suite dùng xUnit, NSubstitute và SQLite in-memory. Phạm vi hiện có gồm:

- Auth service, Google identity verifier và login page.
- JWT/security hardening.
- Category, Link, Tag, Discover và Shared Box business rules.
- Controller authorization boundary và response.
- Platform detector, thumbnail, URL/embed.
- Dashboard DAO/service/controller.
- Bookmarklet service, page binding và script builder.
- Database smoke test.

Kết quả xác minh ngày 26/07/2026:

| Lệnh | Kết quả |
|---|---|
| `dotnet build .\LinkBox.sln --configuration Release --no-restore` | Thành công, 0 warning, 0 error |
| `dotnet test .\LinkBox.sln --configuration Release --no-build --no-restore` | 158 passed, 0 failed, 0 skipped |

Build `Release` được dùng để không dừng hai tiến trình API/Client development đang chạy và đang khóa output `Debug`. Package restore trước đó đã hoàn tất.

## 11. Cài đặt và vận hành

Luồng development chuẩn:

1. Restore solution và local tool.
2. Trust HTTPS development certificate.
3. Cấu hình SQL Server connection string khi cần.
4. Tạo JWT signing key bằng User Secrets.
5. Cấu hình Google OAuth bằng User Secrets nếu sử dụng.
6. Chạy EF Core migrations.
7. Build/test solution.
8. Chạy API ở `https://localhost:7028`.
9. Chạy Razor Client ở `https://localhost:7065`.
10. Kiểm tra health endpoint và Swagger.

Xem [Hướng dẫn cài đặt](Development-Setup.md) để có lệnh PowerShell theo từng bước và phần xử lý lỗi.

## 12. Hạn chế và hướng phát triển

Các mục chưa được báo cáo là hoàn tất:

- Integration test qua HTTP host thật cho toàn bộ hành trình Auth/Link/Discover/Shared Box.
- E2E tự động trên trình duyệt cho các hành trình Razor Pages.
- Bộ dữ liệu/kịch bản thuyết trình chính thức.
- Production secret/configuration, publish/deploy và smoke test trên môi trường public.

Các mục này được giữ nguyên trong [Kế hoạch phát triển](Ke-Hoach-Phat-Trien-LinkBox.md), tránh đánh đồng kết quả development với trạng thái production-ready.

## 13. Kết luận

LinkBox đã hình thành đầy đủ một ứng dụng phân lớp .NET 8: Razor Pages cung cấp giao diện, Web API kiểm soát identity và contract, service thực thi business rule, repository/DAO quản lý truy cập dữ liệu và EF Core lưu trữ trên SQL Server. Các luồng chính về quản lý link, cộng đồng, cộng tác, dashboard và bookmarklet đã có kiểm thử tự động; ranh giới owner/member được kiểm tra tại server để bảo vệ dữ liệu giữa người dùng.

Bộ tài liệu bàn giao gồm README, ERD, API reference, hướng dẫn cài đặt và báo cáo này; tất cả đều liên kết về source/configuration hiện tại.
