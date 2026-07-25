# Hướng dẫn AI làm việc với LinkBox

File này áp dụng cho toàn bộ repository. Mọi AI coding agent phải đọc file ý tưởng, kế hoạch phát triển và mã nguồn hiện có trước khi thay đổi dự án.

## 1. Mục tiêu dự án

LinkBox là ứng dụng quản lý, phân loại và chia sẻ liên kết đa nền tảng dành cho người dùng đăng nhập.

Stack bắt buộc:

- ASP.NET Core Web API trên .NET 8.
- ASP.NET Core Razor Pages cho client.
- Entity Framework Core Code First và SQL Server.
- JWT cho xác thực API.
- Kiến trúc hiện có gồm BusinessObjects, DataAccess, Repositories, Services, WebAPI và RazorPagesClient.

Tài liệu nguồn:

- Ý tưởng sản phẩm: `LinkBox/docs/Y-Tuong-Du-An-LinkBox-Solo.md`.
- Checklist triển khai: `LinkBox/docs/Ke-Hoach-Phat-Trien-LinkBox.md`.

## 2. Quy trình bắt buộc

Trước khi sửa code:

1. Đọc yêu cầu mới nhất của người dùng và các tài liệu liên quan.
2. Kiểm tra `git status`; không xóa hoặc hoàn tác thay đổi không do mình tạo ra.
3. Đọc các file hiện có trong đúng layer trước khi đề xuất abstraction mới.
4. Xác định phạm vi nhỏ nhất có thể hoàn thành trọn luồng.
5. Với frontend, thực hiện Design Read theo mục 3 trước khi sửa giao diện.

Trong khi triển khai:

1. Làm theo vertical slice: entity/migration nếu cần, DAO, repository, service, DTO, controller, Razor Page và kiểm thử.
2. Hoàn thành một luồng chạy được trước khi mở sang chức năng kế tiếp.
3. Dùng pattern và thư viện sẵn có; chỉ thêm dependency khi đã kiểm tra project file và thật sự cần.
4. Không để placeholder, dummy token, mật khẩu thô hoặc dữ liệu giả trong luồng đã tuyên bố hoàn thành.
5. Cập nhật checkbox trong kế hoạch chỉ sau khi chức năng đã chạy và được kiểm thử.

Trước khi kết thúc:

1. Chạy format hoặc build/test phù hợp với phạm vi thay đổi.
2. Kiểm tra lại lỗi phân quyền, dữ liệu của user khác và các trạng thái UI.
3. Với giao diện, kiểm tra desktop và mobile, nội dung tràn, tương phản, keyboard focus và trạng thái loading/empty/error.
4. Báo rõ file đã đổi, kết quả kiểm thử và phần chưa thể xác minh.

## 3. Cách dùng Taste Skill

Bộ Taste Skill được cài cục bộ trong `.agents/skills`. Khi dùng một skill, AI phải đọc file `.agents/skills/<skill-name>/SKILL.md` trước khi thiết kế hoặc viết code.

### Chọn đúng skill

| Skill | Khi sử dụng |
|---|---|
| `design-taste-frontend` | Lựa chọn mặc định cho landing page, portfolio và thiết kế frontend mới. |
| `gpt-taste` | Biến thể nghiêm ngặt hơn cho GPT/Codex khi cần layout và motion táo bạo. |
| `redesign-existing-projects` | Audit và cải tiến giao diện đang tồn tại trước khi sửa code. |
| `minimalist-ui` | Giao diện sản phẩm tối giản, rõ ràng, phù hợp công cụ làm việc. |
| `high-end-visual-design` | Giao diện nhẹ, tinh tế, nhiều khoảng thở và cảm giác cao cấp. |
| `industrial-brutalist-ui` | Chỉ dùng khi người dùng yêu cầu phong cách brutalist/công nghiệp. |
| `stitch-design-taste` | Khi đầu ra cần tương thích Google Stitch hoặc xuất `DESIGN.md`. |
| `full-output-enforcement` | Khi yêu cầu phải giao đầy đủ, không placeholder hoặc phần bỏ dở. |
| `image-to-code` | Quy trình tạo/tham chiếu hình ảnh, phân tích rồi triển khai giao diện. |
| `imagegen-frontend-web` | Tạo hình tham chiếu cho website, không trực tiếp sinh code. |
| `imagegen-frontend-mobile` | Tạo hình tham chiếu cho luồng màn hình mobile. |
| `brandkit` | Tạo bảng nhận diện thương hiệu, palette, font và hướng logo. |
| `design-taste-frontend-v1` | Chỉ dùng khi cần tương thích hành vi v1; mặc định ưu tiên bản hiện tại. |

Không trộn nhiều skill phong cách đối nghịch trong cùng một màn hình. Chọn một skill thiết kế chính; có thể kết hợp thêm một skill quy trình như `redesign-existing-projects`, `image-to-code` hoặc `full-output-enforcement` khi nhiệm vụ thật sự cần.

### Khi phải dùng

- Dùng `design-taste-frontend` đầy đủ khi tạo landing page, portfolio hoặc trang mang tính trình bày thương hiệu.
- Dùng quy trình audit-first khi người dùng yêu cầu cải tiến giao diện hiện có.
- Với màn hình sản phẩm LinkBox như My Links, Category, Shared Box và Dashboard, ưu tiên `minimalist-ui` hoặc dùng các nguyên tắc phù hợp từ `design-taste-frontend`. Không ép layout landing page vào công cụ vận hành.
- Không dùng các mặc định React, Next.js hoặc Tailwind của skill để thay thế Razor Pages và Bootstrap hiện có.

### Design Read mặc định cho LinkBox

Trước mỗi tác vụ frontend, AI phải nêu một câu ngắn theo mẫu:

> Reading this as: a task-focused, modern tech link management product for students and knowledge workers, with a sleek Dark Theme interface built on Razor Pages and Bootstrap.

Nếu yêu cầu đã rõ, nêu Design Read rồi bắt tay làm. Chỉ hỏi một câu khi có hai hướng thiết kế khác biệt thật sự và không thể suy ra từ ngữ cảnh.

Thiết lập gợi ý cho màn hình sản phẩm LinkBox:

- `DESIGN_VARIANCE: 4` - bố cục có nhịp điệu nhưng dễ quét và dễ học.
- `MOTION_INTENSITY: 3` - chuyển động ngắn, có mục đích, hỗ trợ reduced motion.
- `VISUAL_DENSITY: 7` - đủ thông tin cho thao tác lặp lại nhưng không chật chội.

Các giá trị này có thể đổi theo yêu cầu cụ thể của người dùng.

### Nguyên tắc giao diện LinkBox

- **Phong cách chủ đạo**: Giao diện công cụ công nghệ hiện đại (Modern Tech Tool), thiết kế tối giản (Minimalist), chủ đạo Dark Theme (Palette Slate/Zinc `#0f172a`, card `#1e293b`, accent Indigo `#6366f1` / Emerald `#10b981`).
- Màn hình đầu tiên là ứng dụng thực tế, không phải landing page quảng cáo.
- Ưu tiên tìm kiếm, lọc, thêm link và truy cập bộ sưu tập trong viewport đầu.
- Dùng card cho từng Link hoặc item lặp lại; không lồng card và không biến toàn bộ section thành card nổi.
- Dùng icon cho hành động quen thuộc; dùng text hoặc icon kèm text cho lệnh cần diễn đạt rõ.
- Chỉ dùng một hệ icon nhất quán. Không tự vẽ SVG nếu thư viện phù hợp đã có.
- Không mặc định dùng gradient tím/xanh, glassmorphism, bento trang trí hoặc hero căn giữa.
- Dùng một hệ màu, thang bo góc và thang spacing nhất quán.
- Không dùng headline khổng lồ trong dashboard, sidebar, modal hoặc form.
- Label luôn nằm phía trên input; error nằm bên dưới; placeholder không thay thế label.
- Button text không được xuống dòng trên desktop.
- Mọi danh sách phải có loading, empty, error và populated state.
- Mọi form phải có submitting, validation error, API error và success feedback.
- Tôn trọng `prefers-reduced-motion`; animation không được chặn thao tác.
- Tương phản, focus state và thao tác bàn phím phải đạt mức sử dụng thực tế.

### Audit trước khi redesign

1. Chụp hoặc quan sát trang hiện tại ở desktop và mobile.
2. Ghi nhận thứ bậc nội dung, luồng thao tác, component đang dùng và vấn đề cụ thể.
3. Giữ nguyên hành vi, route và dữ liệu trừ khi yêu cầu nói rõ phải đổi.
4. Sửa theo thứ tự: cấu trúc, spacing, typography, màu sắc, component, sau cùng mới đến motion.
5. So sánh lại trước/sau bằng screenshot và kiểm tra không có overlap hoặc nội dung bị cắt.

## 4. Quy tắc kiến trúc

Hướng phụ thuộc:

```text
BusinessObjects <- DataAccess <- Repositories <- Services <- WebAPI
                                                    ^
                                                    |
                                           RazorPagesClient gọi HTTP API
```

- BusinessObjects chứa entity, enum và DTO; không phụ thuộc UI hay database infrastructure.
- DataAccess chứa `LinkBoxDbContext`, EF configuration, DAO và migrations.
- Repository bao bọc truy cập dữ liệu; service chứa business rule.
- Controller mỏng: validate request, lấy identity từ claims, gọi service và trả HTTP response.
- Razor Pages Client gọi Web API qua `HttpClient`; không truy cập `LinkBoxDbContext` trực tiếp.
- Không trả EF entity trực tiếp từ public API. Dùng DTO riêng cho create, update, list và detail.
- Không nhận `UserId` của dữ liệu cá nhân từ client. Lấy user hiện tại từ JWT claims.
- Mọi query dữ liệu cá nhân phải lọc theo owner hoặc membership ở phía server.

## 5. EF Core Code First

- Chốt entity, relationship, index và delete behavior trước Initial Migration.
- Migrations nằm trong `LinkBox.DataAccess/Migrations`.
- Startup project của lệnh EF là `LinkBoxWebAPI`.
- Không sửa migration đã áp dụng ở môi trường dùng chung; tạo migration mới.
- Không dùng `EnsureCreated` thay cho migrations.
- Connection string và JWT secret thật phải đến từ user secrets hoặc environment variables.

Lệnh chuẩn từ thư mục `LinkBox`:

```powershell
dotnet tool run dotnet-ef migrations add <MigrationName> --project .\LinkBox.DataAccess --startup-project .\LinkBoxWebAPI --output-dir Migrations
dotnet tool run dotnet-ef database update --project .\LinkBox.DataAccess --startup-project .\LinkBoxWebAPI
```

## 6. Bảo mật và dữ liệu

- Băm mật khẩu bằng API chuẩn như `PasswordHasher<TUser>` hoặc BCrypt.
- JWT phải kiểm tra issuer, audience, expiration, signature và role khi cần.
- Validate URL, chỉ chấp nhận scheme cho phép và không render raw URL thành HTML/embed source.
- Embed chỉ nhận domain allowlist và ID video đã parse.
- Ngăn IDOR ở Link, Category, Like, Clone và Shared Box.
- Like/Unlike và các thao tác tương tác nên idempotent.
- Clone tạo bản ghi độc lập và mặc định Private.
- Xóa link khỏi Shared Box chỉ xóa quan hệ `SharedBoxLink`, không xóa link cá nhân gốc.
- Không commit secret, token, connection string production hoặc dữ liệu nhạy cảm.

## 7. Chất lượng code

- Giữ nullable reference types và implicit usings theo cấu hình hiện tại.
- Dùng async cho I/O và truyền `CancellationToken` khi mở rộng public API.
- Tên public API bằng tiếng Anh, rõ nghĩa và nhất quán với domain.
- Comment chỉ giải thích quyết định khó hiểu, không mô tả lại code.
- Không refactor ngoài phạm vi khi chưa cần cho chức năng hiện tại.
- Ưu tiên truy vấn aggregate trong SQL thay vì load toàn bộ dữ liệu vào bộ nhớ.
- Pagination là bắt buộc cho danh sách Link, Discover và dữ liệu có thể tăng lớn.

## 8. Kiểm thử và Definition of Done

Tối thiểu trước khi đánh dấu một chức năng hoàn thành:

```powershell
dotnet build .\LinkBox\LinkBox.sln
dotnet test .\LinkBox\LinkBox.sln
```

Ngoài build thành công, phải xác minh:

- Luồng thành công chạy end-to-end từ Razor Page đến SQL Server.
- Validation và lỗi API hiển thị rõ trên giao diện.
- User A không đọc hoặc sửa được dữ liệu riêng của User B.
- Endpoint yêu cầu auth trả `401`; sai quyền trả `403` hoặc `404` theo policy đã chọn.
- Giao diện không overlap, tràn chữ hoặc đổi kích thước bất ngờ trên desktop/mobile.
- Chức năng không làm hỏng các luồng đã hoàn thành trước đó.
