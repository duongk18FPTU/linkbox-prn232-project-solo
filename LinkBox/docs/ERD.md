# LinkBox Entity Relationship Diagram

ERD này phản ánh model EF Core hiện tại trong `LinkBoxDbContext` và chín bảng nghiệp vụ của database `LinkBoxDb`.

```mermaid
erDiagram
    USER {
        int Id PK
        nvarchar_255 Email UK
        nvarchar_max PasswordHash
        nvarchar_50 Username UK
        nvarchar_500 AvatarUrl "nullable"
        int Role
        datetime2 CreatedAt
        datetime2 UpdatedAt "nullable"
    }

    CATEGORY {
        int Id PK
        nvarchar_200 Name
        nvarchar_500 Description "nullable"
        int UserId FK
        datetime2 CreatedAt
        datetime2 UpdatedAt "nullable"
    }

    LINK {
        int Id PK
        nvarchar_2048 Url
        nvarchar_500 Title
        nvarchar_1000 Note "nullable"
        int Platform
        nvarchar_2048 ThumbnailUrl "nullable"
        int Visibility
        int UserId FK
        int CategoryId FK "nullable"
        datetime2 CreatedAt
        datetime2 UpdatedAt "nullable"
    }

    TAG {
        int Id PK
        nvarchar_100 Name UK
    }

    LINK_TAG {
        int LinkId PK, FK
        int TagId PK, FK
    }

    LIKE {
        int Id PK
        int UserId FK
        int LinkId FK
        datetime2 CreatedAt
    }

    SHARED_BOX {
        int Id PK
        nvarchar_200 Name
        nvarchar_500 Description "nullable"
        int OwnerId FK
        datetime2 CreatedAt
        datetime2 UpdatedAt "nullable"
    }

    SHARED_BOX_MEMBER {
        int Id PK
        int SharedBoxId FK
        int UserId FK
        datetime2 JoinedAt
    }

    SHARED_BOX_LINK {
        int Id PK
        int SharedBoxId FK
        int LinkId FK
        int AddedByUserId FK
        datetime2 AddedAt
    }

    USER ||--o{ CATEGORY : owns
    USER ||--o{ LINK : owns
    CATEGORY o|--o{ LINK : classifies
    LINK ||--o{ LINK_TAG : has
    TAG ||--o{ LINK_TAG : labels
    USER ||--o{ LIKE : creates
    LINK ||--o{ LIKE : receives
    USER ||--o{ SHARED_BOX : owns
    SHARED_BOX ||--o{ SHARED_BOX_MEMBER : has
    USER ||--o{ SHARED_BOX_MEMBER : joins
    SHARED_BOX ||--o{ SHARED_BOX_LINK : contains
    LINK ||--o{ SHARED_BOX_LINK : references
    USER ||--o{ SHARED_BOX_LINK : contributes
```

## Ràng buộc và index

| Bảng | Ràng buộc |
|---|---|
| `Users` | Unique `Email`; unique `Username` |
| `Categories` | Unique `(UserId, Name)`, vì tên chỉ cần duy nhất trong từng tài khoản |
| `Tags` | Unique `Name`; tag dùng chung toàn hệ thống |
| `LinkTags` | Composite primary key `(LinkId, TagId)` |
| `Likes` | Unique `(UserId, LinkId)`, bảo đảm mỗi user chỉ like một link một lần |
| `SharedBoxMembers` | Unique `(SharedBoxId, UserId)` |
| `SharedBoxLinks` | Unique `(SharedBoxId, LinkId)` |

## Enum lưu trong database

| Enum | Giá trị |
|---|---|
| `Platform` | `YouTube = 0`, `TikTok = 1`, `Facebook = 2`, `Instagram = 3`, `Other = 4`, `GitHub = 5` |
| `Visibility` | `Private = 0`, `Public = 1` |
| `UserRole` | `User = 0`, `Admin = 1` |

## Delete behavior

| Quan hệ | Hành vi |
|---|---|
| `User -> Links`, `User -> Categories`, `User -> SharedBoxes` | Cascade |
| `Category -> Links` | Không cascade. Service đặt `CategoryId = null` trước khi xóa category để giữ link |
| `Link -> LinkTags`, `Tag -> LinkTags` | Cascade |
| `Link -> Likes` | Cascade |
| `User -> Likes` | No action để tránh multiple cascade paths trên SQL Server |
| `SharedBox -> SharedBoxMembers`, `SharedBox -> SharedBoxLinks` | Cascade |
| `User -> SharedBoxMembers` | No action |
| `Link -> SharedBoxLinks`, `User -> SharedBoxLinks` | No action |

Xóa một quan hệ `SharedBoxLink` hoặc xóa Shared Box không xóa link cá nhân gốc. Đây là ràng buộc nghiệp vụ được thực thi trong service và phù hợp với quan hệ tham chiếu trong database.

## Quy tắc sở hữu dữ liệu

- `UserId` của Category, Link và Like luôn được suy ra từ JWT ở server.
- Link riêng chỉ owner được đọc/sửa/xóa.
- Shared Box chỉ owner hoặc member đọc được.
- Chỉ owner đổi thông tin, xóa box và quản lý thành viên.
- Thành viên chỉ thêm link thuộc thư viện của chính họ và chỉ xóa đóng góp của họ; owner có thể xóa mọi link khỏi box.
- Truy cập tài nguyên không thuộc phạm vi thường trả `404` để không tiết lộ tài nguyên của user khác.

## Nguồn đối chiếu

- Entity: `LinkBox.BusinessObjects/Entities`
- Enum: `LinkBox.BusinessObjects/Enums`
- EF configuration: `LinkBox.DataAccess/LinkBoxDbContext.cs`
- Migration: `LinkBox.DataAccess/Migrations`
