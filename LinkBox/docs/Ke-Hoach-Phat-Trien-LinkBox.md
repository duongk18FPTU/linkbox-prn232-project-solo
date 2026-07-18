# Kế hoạch phát triển LinkBox

Tài liệu này chuyển ý tưởng trong `Y-Tuong-Du-An-LinkBox-Solo.md` thành thứ tự triển khai có thể theo dõi. Mỗi mục chỉ được đánh dấu `[x]` khi đã đạt tiêu chí hoàn thành và đã kiểm thử.

## 1. Trạng thái xuất phát

- [x] Đã tạo solution .NET 8 gồm BusinessObjects, DataAccess, Repositories, Services, Web API và Razor Pages Client.
- [x] Đã tạo bộ khung entity, `LinkBoxDbContext`, DAO, repository, service và một số DTO.
- [x] Solution hiện tại build thành công, 0 warning và 0 error.
- [ ] Repo chưa có EF Core migration, connection string và quy trình tạo database.
- [ ] Web API chưa có controller.
- [ ] Xác thực hiện vẫn dùng mật khẩu thô và dummy token, chưa thể xem là hoàn thành.
- [ ] Razor Pages Client mới là template mặc định, chưa kết nối Web API.

> Lưu ý: việc một file/service đã tồn tại chỉ có nghĩa là đã có bộ khung. Checklist chức năng bên dưới vẫn để `[ ]` cho đến khi luồng API, giao diện và kiểm thử đều chạy được.

## 2. Quy ước hoàn thành

Một chức năng chỉ được đánh dấu hoàn thành khi đáp ứng tất cả điều kiện sau:

- [ ] Business rule và phân quyền đúng với tài khoản đăng nhập.
- [ ] API trả đúng status code và lỗi theo một định dạng thống nhất.
- [ ] Razor Pages có đầy đủ trạng thái loading, rỗng, thành công và lỗi.
- [ ] Dữ liệu được lưu/đọc đúng từ SQL Server, không dùng dữ liệu giả.
- [ ] Có kiểm thử cho luồng thành công, dữ liệu sai và truy cập trái phép.
- [ ] `dotnet build LinkBox.sln` thành công, không có warning/error mới.

## 3. Thứ tự phát triển

### Giai đoạn 1 - EF Core Code First và database

Mục tiêu: chốt mô hình dữ liệu trước khi viết controller và giao diện.

- [ ] Rà soát các entity `User`, `Link`, `Category`, `Tag`, `LinkTag`, `Like`, `SharedBox`, `SharedBoxMember`, `SharedBoxLink`.
- [ ] Chốt required/optional, độ dài chuỗi, enum, foreign key, unique index và delete behavior.
- [ ] Bổ sung unique index `(UserId, Name)` cho Category nếu tên danh mục chỉ cần duy nhất trong từng tài khoản.
- [ ] Chốt quy tắc Tag: tag dùng chung toàn hệ thống hoặc thuộc từng User; cập nhật model trước Initial Migration.
- [ ] Bổ sung `UpdatedAt` cho các bảng cần theo dõi cập nhật nếu đồ án yêu cầu.
- [ ] Thêm connection string `DefaultConnection` vào `LinkBoxWebAPI/appsettings.Development.json`; không commit mật khẩu thật.
- [ ] Thêm package `Microsoft.EntityFrameworkCore.Design` phiên bản 8.0.11 vào startup project WebAPI.
- [ ] Đồng bộ `dotnet-ef` về major version 8 để trùng với runtime EF Core của dự án.
- [ ] Tạo migration `InitialCreate` trong project DataAccess.
- [ ] Kiểm tra code migration, đặc biệt các khóa ngoại và cascade path của SQL Server.
- [ ] Chạy migration tạo database `LinkBoxDb`.
- [ ] Kiểm tra đủ 9 bảng, khóa chính, khóa ngoại và index trong SQL Server.
- [ ] Thêm seed tối thiểu cho tài khoản demo/danh mục mẫu theo cách không lộ mật khẩu.
- [ ] Xác minh ứng dụng kết nối database và thực hiện được một truy vấn smoke test.

Lệnh chạy từ thư mục `LinkBox` sau khi đã chốt model:

```powershell
dotnet new tool-manifest
dotnet tool install dotnet-ef --version 8.0.11
dotnet add .\LinkBoxWebAPI\LinkBoxWebAPI.csproj package Microsoft.EntityFrameworkCore.Design --version 8.0.11
dotnet tool run dotnet-ef migrations add InitialCreate --project .\LinkBox.DataAccess --startup-project .\LinkBoxWebAPI --output-dir Migrations
dotnet tool run dotnet-ef database update --project .\LinkBox.DataAccess --startup-project .\LinkBoxWebAPI
```

Kiểm tra hoàn thành:

```powershell
dotnet tool run dotnet-ef migrations list --project .\LinkBox.DataAccess --startup-project .\LinkBoxWebAPI
dotnet build .\LinkBox.sln
```

### Giai đoạn 2 - Nền tảng Web API

- [ ] Cấu hình controller, Swagger JWT, CORS cho Razor Client và `HttpClient`.
- [ ] Tạo response/error model thống nhất và global exception handler.
- [ ] Thêm validation cho DTO; không bind entity trực tiếp từ request.
- [ ] Tạo helper lấy `UserId` và `Role` từ JWT claims.
- [ ] Thiết lập pagination, sort và filter convention cho API danh sách.
- [ ] Không nhận `userId` của dữ liệu cá nhân từ client; lấy từ token.
- [ ] Thêm health check cho API và database.

### Giai đoạn 3 - Đăng ký, đăng nhập và bảo mật JWT

- [ ] Hoàn thiện DTO đăng ký và đăng nhập kèm validation.
- [ ] Băm mật khẩu bằng `PasswordHasher<TUser>` hoặc BCrypt; tuyệt đối không lưu/so sánh mật khẩu thô.
- [ ] Từ chối email trùng, chuẩn hóa email và không tiết lộ tài khoản có tồn tại khi đăng nhập sai.
- [ ] Sinh JWT thật gồm `sub/userId`, email, role, issuer, audience và expiration.
- [ ] Tạo `AuthController`: register, login và endpoint lấy profile hiện tại.
- [ ] Bảo vệ endpoint cá nhân bằng `[Authorize]`; endpoint admin bằng role policy nếu cần.
- [ ] Cấu hình Razor Client gọi API, lưu token trong cookie bảo mật phía server và tự động gắn Bearer token.
- [ ] Tạo trang Register, Login, Logout và AccessDenied.
- [ ] Kiểm thử token hợp lệ, hết hạn, sai chữ ký và truy cập không token.

### Giai đoạn 4 - Quản lý danh mục và tag

- [ ] Tạo CRUD Category API theo đúng owner.
- [ ] Không cho xem/sửa/xóa Category của người khác.
- [ ] Quy định khi xóa Category: Link được giữ lại và `CategoryId` về null.
- [ ] Tạo API gợi ý/tìm kiếm tag và logic get-or-create Tag.
- [ ] Chuẩn hóa tên Tag để tránh trùng do hoa-thường/khoảng trắng.
- [ ] Tạo giao diện danh sách, thêm, sửa, xóa Category.
- [ ] Kiểm thử Category và Tag ownership/duplicate.

### Giai đoạn 5 - Quản lý link cá nhân

- [ ] Hoàn thiện DTO create, update, detail và list item.
- [ ] Validate URL chỉ chấp nhận `http/https`, giới hạn độ dài và xử lý URL không hợp lệ.
- [ ] Tự động nhận diện YouTube, TikTok, Facebook, Instagram và Other từ hostname an toàn.
- [ ] Trích video ID YouTube và tạo thumbnail URL; có fallback khi không lấy được.
- [ ] Tạo CRUD Link API, chỉ owner được xem/sửa/xóa link Private.
- [ ] Gắn/đổi Category và đồng bộ tập Tag khi tạo/cập nhật Link.
- [ ] Tạo API danh sách có pagination, tìm kiếm keyword, Category, Tag, Platform và Visibility.
- [ ] Tạo Razor Pages dạng card grid cho My Links.
- [ ] Tạo trang/form thêm và sửa Link; hỗ trợ URL được điền sẵn từ query string.
- [ ] Tạo xác nhận xóa, empty state và thông báo kết quả.
- [ ] Kiểm thử ownership, filter kết hợp, URL trùng và thumbnail fallback.

### Giai đoạn 6 - Embed Engine / xem tại chỗ

- [ ] Tạo service chuyển URL hỗ trợ thành embed URL hợp lệ.
- [ ] Hỗ trợ YouTube iframe theo video ID, không đưa raw URL trực tiếp vào HTML.
- [ ] Hỗ trợ TikTok theo phương án embed được nền tảng cho phép; có nút mở link gốc khi embed thất bại.
- [ ] Tạo modal/quick-view trên My Links và trang Discover.
- [ ] Dùng allowlist domain, encode output và CSP phù hợp để hạn chế XSS/clickjacking.
- [ ] Kiểm thử link hỗ trợ, link không hỗ trợ, video bị xóa/private và giao diện mobile.

### Giai đoạn 7 - Quyền riêng tư và trang Discover

- [ ] Hoàn thiện chuyển đổi Visibility Private/Public của link bởi owner.
- [ ] Tạo API Discover chỉ trả link Public, có pagination/search/filter/sort.
- [ ] Tạo trang Discover và trang chi tiết link Public.
- [ ] Tạo Like/Unlike idempotent; mỗi user chỉ có một Like trên một Link.
- [ ] Hiển thị like count và trạng thái đã like.
- [ ] Tạo Clone: sao chép URL, title, note được phép, platform/thumbnail và tag về kho cá nhân của user hiện tại.
- [ ] Link clone mặc định là Private và không dùng chung entity với link nguồn.
- [ ] Kiểm thử không rò rỉ link Private và xử lý link nguồn đổi về Private/bị xóa.

### Giai đoạn 8 - Collaborative Shared Boxes

- [ ] Tạo CRUD Shared Box; owner được đổi tên, mô tả và xóa box.
- [ ] Tạo API mời thành viên bằng email đã đăng ký.
- [ ] Chặn mời trùng, tự mời chính mình và truy cập của người không phải thành viên.
- [ ] Tạo danh sách box do mình sở hữu và box mình tham gia.
- [ ] Cho owner/member thêm Link vào box theo quy tắc đã chốt.
- [ ] Khi xóa Link khỏi box, chỉ xóa `SharedBoxLink`, không xóa Link cá nhân gốc.
- [ ] Chốt quyền xóa đóng góp: owner xóa mọi link; member chỉ xóa link mình thêm, hoặc tất cả member đều được xóa theo đề bài.
- [ ] Tạo API rời box, xóa thành viên và xử lý owner không được rời box khi chưa chuyển quyền.
- [ ] Tạo giao diện danh sách, chi tiết, thành viên và link trong Shared Box.
- [ ] Kiểm thử ma trận quyền owner/member/non-member và các thao tác đồng thời.

### Giai đoạn 9 - Dashboard thống kê

- [ ] Tạo thống kê tổng Link, Category, Shared Box và Link Public của user.
- [ ] Tạo dữ liệu biểu đồ số Link theo Platform của user.
- [ ] Tạo dữ liệu tần suất lưu Link theo ngày trong 7 ngày gần nhất.
- [ ] Tạo thống kê Category được user lưu nhiều nhất.
- [ ] Chốt nghĩa của "chủ đề xu hướng": Category hay Tag trên các Link Public.
- [ ] Tối ưu truy vấn aggregate tại database, không load toàn bộ Link vào bộ nhớ.
- [ ] Tạo Dashboard Razor Page bằng Chart.js và empty state.
- [ ] Kiểm thử timezone, user chưa có dữ liệu và tập dữ liệu lớn.

### Giai đoạn 10 - Bookmarklet

- [ ] Tạo trang hướng dẫn/cài đặt Bookmarklet trong tài khoản.
- [ ] Viết bookmarklet lấy `window.location.href` và chuyển đến trang Add Link của LinkBox.
- [ ] Trang Add Link đọc, decode và validate query parameter URL.
- [ ] Nếu chưa đăng nhập, chuyển Login và quay lại form Add Link sau khi thành công.
- [ ] Đảm bảo bookmarklet không chứa JWT hay secret.
- [ ] Kiểm thử trên Chrome và Edge với YouTube, TikTok, Facebook, Instagram.

### Giai đoạn 11 - Hoàn thiện sản phẩm

- [ ] Chuẩn hóa layout, navigation và responsive cho desktop/mobile.
- [ ] Bổ sung accessibility cơ bản: label, keyboard, focus, contrast và alt text.
- [ ] Thêm rate limit cho Auth và các endpoint tương tác nếu cần.
- [ ] Rà soát XSS, CSRF/cookie, open redirect, IDOR, secret và logging dữ liệu nhạy cảm.
- [ ] Thêm unit test cho PlatformDetector, ThumbnailExtractor, JWT và business rules.
- [ ] Thêm integration test cho Auth, Link, Discover, Like/Clone và Shared Box authorization.
- [ ] Kiểm thử end-to-end các hành trình chính trên Razor Pages.
- [ ] Chạy `dotnet format`, `dotnet test` và `dotnet build`.
- [ ] Tạo dữ liệu demo và kịch bản thuyết trình.
- [ ] Hoàn thiện README, ERD, API document, hướng dẫn cài đặt và báo cáo.
- [ ] Cấu hình production connection string/JWT secret bằng environment variables.
- [ ] Publish/deploy API, Client và SQL Server; chạy smoke test trên môi trường deploy.

## 4. Lịch gợi ý 14 ngày

| Ngày | Mục tiêu bắt buộc | Đầu ra cuối ngày |
|---|---|---|
| 1 | Giai đoạn 1 | Model chốt, Initial Migration, database tạo thành công |
| 2 | Giai đoạn 2 | Nền tảng API, validation, error handling, Swagger/CORS |
| 3 | Giai đoạn 3 - backend | Register/Login/JWT/Profile chạy trên Swagger |
| 4 | Giai đoạn 3 - frontend | Register/Login/Logout từ Razor Client chạy end-to-end |
| 5 | Giai đoạn 4 | Category và Tag hoàn thành cả API lẫn UI |
| 6 | Giai đoạn 5 - backend | CRUD Link, platform, thumbnail, Category/Tag |
| 7 | Giai đoạn 5 - frontend | My Links, form, search và filter chạy end-to-end |
| 8 | Giai đoạn 6 | Quick view và Embed Engine có fallback |
| 9 | Giai đoạn 7 | Discover, Public/Private, Like và Clone |
| 10 | Giai đoạn 8 - backend | Shared Box, invite/member và ma trận quyền |
| 11 | Giai đoạn 8 - frontend | Luồng Shared Box hoàn chỉnh trên Razor Pages |
| 12 | Giai đoạn 9 | Dashboard và các truy vấn aggregate |
| 13 | Giai đoạn 10 | Bookmarklet và luồng quay lại sau Login |
| 14 | Giai đoạn 11 | Test, bảo mật, responsive, tài liệu và demo |

## 5. Mốc nghiệm thu

- [ ] M1 - Database Ready: migration và database có thể tạo lại từ đầu bằng một lệnh.
- [ ] M2 - Authentication Ready: hai tài khoản đăng nhập và không đọc dữ liệu riêng của nhau.
- [ ] M3 - Core MVP: người dùng lưu, phân loại, tìm kiếm và xem nhanh link cá nhân.
- [ ] M4 - Community Ready: Public/Private, Discover, Like và Clone đúng quyền.
- [ ] M5 - Collaboration Ready: Shared Box và mọi thao tác owner/member đúng ma trận quyền.
- [ ] M6 - Submission Ready: Dashboard, Bookmarklet, test, tài liệu và bản deploy hoạt động.

## 6. Thứ tự ưu tiên khi trễ tiến độ

Nếu không đủ 14 ngày, giữ đúng thứ tự sau:

1. Bắt buộc: EF Core, Auth, Category/Tag, CRUD Link, platform/thumbnail, search/filter và Private/Public.
2. Điểm nhấn chính: Embed, Discover, Like và Clone.
3. Nâng cao: Shared Box và Dashboard.
4. Có thể cắt giảm sau cùng: Bookmarklet, biểu đồ xu hướng toàn hệ thống và các hiệu ứng giao diện.
