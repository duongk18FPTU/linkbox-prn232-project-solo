# 📦 LinkBox

> **Hệ thống tổng hợp, quản lý và chia sẻ liên kết nội dung đa nền tảng**

LinkBox là chiếc "hộp thần kỳ" giúp bạn gom tất cả các liên kết hay ho từ YouTube, TikTok, Facebook, Instagram về **một nơi duy nhất**, phân loại thông minh theo từng lĩnh vực để tìm kiếm lại chỉ trong vài giây.

---

## ✨ Tính năng chính

### 🔗 Lưu trữ & Nhận diện tự động
- Dán URL → hệ thống tự nhận diện nền tảng và gắn logo tương ứng
- Tự động lấy thumbnail cho video YouTube
- Phân loại theo danh mục và gắn thẻ Tag

### 🎬 Trình xem tại chỗ (Embed Engine)
- Xem video YouTube, TikTok trực tiếp trên LinkBox
- Không cần chuyển hướng hay mở tab mới

### 👥 Đa người dùng & Quyền riêng tư
- Đăng ký/Đăng nhập bảo mật bằng JWT
- Chế độ **Riêng tư** (Private) & **Công khai** (Public)
- Trang Khám phá cộng đồng — thả tim, sao chép link

### 📁 Bộ sưu tập Nhóm (Collaborative Shared Boxes)
- Tạo thư mục chung, mời bạn bè cùng đóng góp link
- Phù hợp chia sẻ tài liệu nhóm học tập

### 📊 Dashboard Thống kê
- Biểu đồ trực quan: nền tảng lưu nhiều nhất, tần suất theo ngày, chủ đề xu hướng

### 🔖 Bookmarklet
- Tiện ích cài trên Bookmark Bar
- Một click lưu link đang xem về LinkBox

---

## 🛠️ Tech Stack

| Layer | Công nghệ |
|---|---|
| **Backend API** | ASP.NET Core Web API (.NET 8) |
| **Frontend** | ASP.NET Core Razor Pages |
| **ORM** | Entity Framework Core |
| **Database** | SQL Server |
| **Authentication** | JWT (JSON Web Token) |

---

## 📁 Cấu trúc dự án

```
LinkBox/
├── LinkBox.sln                      # Solution file
├── LinkBoxWebAPI/                   # Backend - REST API
│   ├── Controllers/                 # API Controllers
│   ├── Models/                      # Entity models
│   ├── DTOs/                        # Data Transfer Objects
│   ├── Services/                    # Business logic
│   ├── Data/                        # DbContext & migrations
│   ├── Program.cs
│   └── appsettings.json
├── LinkBoxRazorPagesClient/         # Frontend - Razor Pages
│   ├── Pages/                       # Razor Pages & PageModels
│   ├── wwwroot/                     # Static files (CSS, JS, images)
│   ├── Program.cs
│   └── appsettings.json
└── docs/                            # Tài liệu dự án
    └── Y-Tuong-Du-An-LinkBox-Solo.md
```

---

## 🚀 Hướng dẫn cài đặt

### Yêu cầu hệ thống

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (hoặc SQL Server Express / LocalDB)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) hoặc VS Code

### Các bước cài đặt

1. **Clone repository**
   ```bash
   git clone https://github.com/<username>/LinkBox.git
   cd LinkBox
   ```

2. **Cấu hình database**

   Tạo file `appsettings.Development.json` trong cả 2 project với connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LinkBoxDb;Trusted_Connection=True;"
     }
   }
   ```

3. **Chạy Migration**
   ```bash
   cd LinkBox/LinkBoxWebAPI
   dotnet ef database update
   ```

4. **Chạy ứng dụng**
   ```bash
   # Terminal 1 - Chạy API
   cd LinkBox/LinkBoxWebAPI
   dotnet run

   # Terminal 2 - Chạy Client
   cd LinkBox/LinkBoxRazorPagesClient
   dotnet run
   ```

---

## 🗺️ Roadmap

- [x] Khởi tạo project structure
- [ ] Thiết kế database & EF Core migrations
- [ ] Đăng ký / Đăng nhập (JWT Authentication)
- [ ] CRUD quản lý link cá nhân
- [ ] Nhận diện nền tảng & lấy thumbnail tự động
- [ ] Embed Engine (xem video tại chỗ)
- [ ] Trang Khám phá cộng đồng
- [ ] Collaborative Shared Boxes
- [ ] Dashboard thống kê
- [ ] Bookmarklet tiện ích

---

## 📄 License

Dự án được phân phối dưới giấy phép [MIT License](LICENSE).

---

## 👤 Tác giả

- **Solo Developer** — Đồ án cuối kỳ PRN232
