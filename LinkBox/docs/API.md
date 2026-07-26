# LinkBox Web API

Tài liệu này mô tả contract HTTP đang được triển khai bởi `LinkBoxWebAPI`.

## Tổng quan

- Base URL development: `https://localhost:7028`
- Swagger UI: `https://localhost:7028/swagger`
- Route prefix: `/api`
- Request/response: JSON
- Thời gian trong response: UTC
- Endpoint có bảo vệ dùng header:

  ```http
  Authorization: Bearer <jwt-token>
  ```

Ngoại trừ đăng ký, đăng nhập, Google Sign-In, health check và dashboard cộng đồng, các endpoint còn lại yêu cầu JWT hợp lệ.

## Response chuẩn

Phần lớn endpoint trả `ApiResponse<T>`:

```json
{
  "success": true,
  "message": "Links retrieved successfully.",
  "data": {},
  "errors": null,
  "timestamp": "2026-07-26T08:30:00Z"
}
```

Lỗi validation/service:

```json
{
  "success": false,
  "message": "Validation failed",
  "data": null,
  "errors": [
    "URL must be an absolute http or https address."
  ],
  "timestamp": "2026-07-26T08:30:00Z"
}
```

Một số nhánh Auth trả object tối giản gồm `success` và `message`; client không nên phụ thuộc vào `data` ở các nhánh đó.

Response phân trang nằm trong `data`:

```json
{
  "items": [],
  "pageIndex": 1,
  "pageSize": 12,
  "totalCount": 0,
  "totalPages": 0,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

Query phân trang dùng chung:

| Tên | Mặc định | Quy tắc |
|---|---:|---|
| `pageIndex` | `1` | Tối thiểu 1 |
| `pageSize` | Tùy endpoint | Từ 1 đến 100 |
| `searchKeyword` | rỗng | Tối đa 200 ký tự |
| `sortBy` | Tùy endpoint | Tối đa 30 ký tự |
| `isDescending` | `false` | Boolean |

## Mã trạng thái

| Status | Ý nghĩa |
|---:|---|
| `200` | Thành công hoặc xóa thành công |
| `201` | Tạo mới/clone thành công |
| `400` | Payload, URL, enum, rule hoặc trạng thái trùng không hợp lệ |
| `401` | Thiếu/sai/hết hạn JWT hoặc sai thông tin đăng nhập |
| `403` | Đã xác thực nhưng không có quyền thực hiện hành động |
| `404` | Không tồn tại hoặc tài nguyên nằm ngoài phạm vi được phép xem |
| `429` | Vượt rate limit; đọc header `Retry-After` và `data.retryAfterSeconds` |
| `500` | Lỗi server không được dự kiến |
| `503` | Health check không kết nối được database |

Việc trả `404` cho nhiều truy cập sai owner/member là chủ ý nhằm giảm khả năng dò ID và rò rỉ dữ liệu.

## Enum

ASP.NET Core hiện serialize enum dưới dạng số:

| Enum | Giá trị |
|---|---|
| `Platform` | `0` YouTube, `1` TikTok, `2` Facebook, `3` Instagram, `4` Other, `5` GitHub |
| `Visibility` | `0` Private, `1` Public |
| `UserRole` | `0` User, `1` Admin |

## Auth

| Method | Route | Auth | Request | Thành công |
|---|---|---|---|---|
| `POST` | `/api/Auth/register` | Không | `RegisterRequestDto` | `200` |
| `POST` | `/api/Auth/login` | Không | `LoginRequestDto` | `200`, trả JWT |
| `GET` | `/api/Auth/profile` | Có | — | `200` |
| `POST` | `/api/Auth/google` | Không | `GoogleLoginDto` | `200`, trả JWT |

Đăng ký:

```json
{
  "username": "student.dev",
  "email": "student@example.com",
  "password": "LinkBox1",
  "confirmPassword": "LinkBox1"
}
```

Quy tắc:

- Username dài 3–50, chỉ gồm chữ, số, `_` và `.`.
- Email hợp lệ, tối đa 255 ký tự.
- Password dài 6–100, có ít nhất một chữ thường, một chữ hoa và một số.
- `confirmPassword` phải khớp.

Đăng nhập; trường `username` nhận username hoặc email:

```json
{
  "username": "student@example.com",
  "password": "LinkBox1"
}
```

`AuthResponseDto`:

```json
{
  "token": "<jwt>",
  "userId": 12,
  "username": "student.dev",
  "email": "student@example.com",
  "role": "User"
}
```

`role` trong Auth/Profile response là tên enum (`"User"` hoặc `"Admin"`), khác với các enum trong request/filter đang dùng giá trị số.

Google endpoint nhận access token do Razor Client lấy sau OAuth callback:

```json
{
  "accessToken": "<google-access-token>"
}
```

API tự xác minh token với Google trước khi tin cậy email/identity; không nhận email từ client làm bằng chứng đăng nhập.

## Category và Tag

| Method | Route | Auth | Request/Query | Thành công |
|---|---|---|---|---|
| `GET` | `/api/Category` | Có | — | `200` |
| `GET` | `/api/Category/{id}` | Có | — | `200` |
| `POST` | `/api/Category` | Có | `CreateCategoryDto` | `201` |
| `PUT` | `/api/Category/{id}` | Có | `UpdateCategoryDto` | `200` |
| `DELETE` | `/api/Category/{id}` | Có | — | `200` |
| `GET` | `/api/Tag/search?q={text}&limit={n}` | Có | `limit` 1–50, mặc định 10 | `200` |

Create/update Category:

```json
{
  "name": "Học .NET",
  "description": "Tài liệu ASP.NET Core và EF Core"
}
```

`name` bắt buộc, tối đa 200 ký tự; `description` tối đa 500. Tên category là duy nhất trong từng user. Xóa category giữ nguyên các link và đặt `CategoryId` của chúng thành `null`.

## Link cá nhân

| Method | Route | Auth | Request/Query | Thành công |
|---|---|---|---|---|
| `GET` | `/api/Link` | Có | `LinkFilterDto` | `200`, phân trang |
| `GET` | `/api/Link/{id}` | Có | — | `200` |
| `POST` | `/api/Link` | Có | `LinkCreateDto` | `201` |
| `PUT` | `/api/Link/{id}` | Có | `LinkUpdateDto` | `200` |
| `PATCH` | `/api/Link/{id}/visibility` | Có | `LinkVisibilityUpdateDto` | `200` |
| `DELETE` | `/api/Link/{id}` | Có | — | `200` |

Filter bổ sung:

| Tên | Kiểu |
|---|---|
| `categoryId` | Positive integer |
| `tag` | String, tối đa 100 |
| `platform` | `Platform?` |
| `visibility` | `Visibility?` |

Mặc định `pageSize=12`, `sortBy=createdAt`, `isDescending=true`.

Create/update:

```json
{
  "url": "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
  "title": "Video tham khảo",
  "note": "Xem lại phần EF Core",
  "visibility": 0,
  "categoryId": 3,
  "tags": ["dotnet", "efcore"]
}
```

Quy tắc chính:

- URL bắt buộc, tuyệt đối, chỉ `http`/`https`, tối đa 2048 ký tự.
- Title bắt buộc, tối đa 500; note tối đa 1000.
- Tối đa 20 tag cho một link; mỗi tag tối đa 100 ký tự.
- Category phải thuộc user hiện tại.
- URL được chuẩn hóa và không được trùng trong thư viện của cùng user.
- Platform và thumbnail được server suy ra, không nhận từ request.
- Mọi truy vấn dùng `CurrentUserId` từ JWT; ID của link user khác trả `404`.

Đổi visibility:

```json
{
  "visibility": 1
}
```

## Discover

Discover chỉ hiển thị link `Public`; vẫn yêu cầu đăng nhập để gắn trạng thái like theo user.

| Method | Route | Auth | Request/Query | Thành công |
|---|---|---|---|---|
| `GET` | `/api/Discover` | Có | `DiscoverFilterDto` | `200`, phân trang |
| `GET` | `/api/Discover/{id}` | Có | — | `200` |
| `PUT` | `/api/Discover/{id}/like` | Có | — | `200` |
| `DELETE` | `/api/Discover/{id}/like` | Có | — | `200` |
| `POST` | `/api/Discover/{id}/clone` | Có | — | `201` |

Filter bổ sung: `tag`, `platform`; mặc định `pageSize=12`, `sortBy=newest`.

Like và unlike idempotent. Clone tạo bản ghi độc lập, luôn đặt `Private`, sao chép tag và không sao chép like. Nếu URL đã tồn tại trong thư viện người gọi, API trả `400`.

## Shared Box

| Method | Route | Auth | Quyền | Request | Thành công |
|---|---|---|---|---|---|
| `GET` | `/api/SharedBox` | Có | Owner/member | Query filter | `200` |
| `GET` | `/api/SharedBox/{id}` | Có | Owner/member | — | `200` |
| `POST` | `/api/SharedBox` | Có | User hiện tại thành owner | Create DTO | `201` |
| `PUT` | `/api/SharedBox/{id}` | Có | Owner | Update DTO | `200` |
| `DELETE` | `/api/SharedBox/{id}` | Có | Owner | — | `200` |
| `POST` | `/api/SharedBox/{id}/members` | Có | Owner | Invite DTO | `201` |
| `DELETE` | `/api/SharedBox/{id}/members/{memberUserId}` | Có | Owner | — | `200` |
| `POST` | `/api/SharedBox/{id}/leave` | Có | Member, không phải owner | — | `200` |
| `POST` | `/api/SharedBox/{id}/links` | Có | Owner/member | Add-link DTO | `201` |
| `DELETE` | `/api/SharedBox/{id}/links/{linkId}` | Có | Owner hoặc người đã thêm link | — | `200` |

List query có `scope=all|owned|joined`, mặc định `all`; `pageSize=12`, `sortBy=updatedAt`, `isDescending=true`.

Create/update:

```json
{
  "name": "Tài liệu ôn thi .NET",
  "description": "Tài liệu chung của nhóm"
}
```

Invite:

```json
{
  "email": "member@example.com"
}
```

Thêm một link thuộc thư viện của chính người gọi:

```json
{
  "linkId": 42
}
```

Xóa link khỏi Shared Box chỉ xóa quan hệ, không xóa link cá nhân gốc. Xóa box cũng giữ các link cá nhân.

## Embed

| Method | Route | Auth | Query | Thành công |
|---|---|---|---|---|
| `GET` | `/api/Embed/{id}` | Có | — | `200` |
| `GET` | `/api/Embed/public` | Có | Pagination filter | `200` |

Preview chỉ được tạo cho link mà user có quyền xem. Server parse video ID và chỉ trả embed HTTPS thuộc:

- `www.youtube-nocookie.com`
- `www.tiktok.com`

Nếu URL không hỗ trợ embed, response trả `isEmbeddable=false`, `embedUrl=null` và fallback message; raw URL không được đưa thẳng vào iframe.

## Dashboard

| Method | Route | Auth | Thành công |
|---|---|---|---|
| `GET` | `/api/Dashboard` | Có | `200`, thống kê riêng của user |
| `GET` | `/api/Dashboard/public` | Không | `200`, aggregate cộng đồng |

Dashboard cá nhân trả tổng link/category/shared box/public link/like nhận được, số link theo platform, theo ngày và top category. Dashboard public chỉ trả aggregate như tổng user, tổng public link/like, top contributor và trending tag; không trả link riêng hay dữ liệu user chi tiết.

## Bookmarklet

| Method | Route | Auth | Request | Thành công |
|---|---|---|---|---|
| `POST` | `/api/Bookmarklet/capture` | Có | `BookmarkletCaptureRequestDto` | `200` |

```json
{
  "url": "https://github.com/dotnet/aspnetcore"
}
```

API chuẩn hóa và kiểm tra URL, nhận diện platform và trả `isAlreadySaved`. Bookmarklet không nhận hoặc lưu JWT; phiên Razor hiện tại thực hiện bước gọi API.

## Health

| Method | Route | Auth | Kết quả |
|---|---|---|---|
| `GET` | `/api/Health` | Không | `200` khi kết nối DB; `503` khi DB degraded |

Health response gồm `status`, `database` và `serverTime`.

## Rate limit

| Policy | Áp dụng | Giới hạn |
|---|---|---|
| Authentication | Register, login, Google login | 10 request/phút/IP, sliding window |
| Interaction | Các mutation link/category/discover/shared box/bookmarklet | Bucket 30 token theo user hoặc IP; bổ sung 10 token/phút |

Khi nhận `429`, client phải chờ theo `Retry-After` thay vì retry liên tục.

## Ví dụ gọi API

PowerShell:

```powershell
$loginBody = @{
    username = "student@example.com"
    password = "LinkBox1"
} | ConvertTo-Json

$login = Invoke-RestMethod `
    -Method Post `
    -Uri "https://localhost:7028/api/Auth/login" `
    -ContentType "application/json" `
    -Body $loginBody

$headers = @{
    Authorization = "Bearer $($login.data.token)"
}

Invoke-RestMethod `
    -Method Get `
    -Uri "https://localhost:7028/api/Link?pageIndex=1&pageSize=12" `
    -Headers $headers
```

Không ghi token thật vào source code hoặc tài liệu. Dùng Swagger Authorize hoặc biến tạm trong terminal development.
