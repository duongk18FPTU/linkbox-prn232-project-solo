# Mẫu Prompt chuẩn khi mở Chat mới cho Dự án LinkBox

Sử dụng mẫu này mỗi khi bắt đầu một phiên chat mới với AI Agent để đảm bảo AI tuân thủ đúng quy trình kiến trúc, quy tắc bảo mật và bộ **Taste Skill** thiết kế giao diện chống "AI-Slop".

---

## 📋 Mẫu Prompt tổng quát (Copy & Điền giai đoạn)

```markdown
Đọc AGENTS.md và các tài liệu dự án liên quan.

Nhiệm vụ: Triển khai <Giai đoạn X - Tên Giai đoạn>
theo LinkBox/docs/Ke-Hoach-Phat-Trien-LinkBox.md.

Yêu cầu bắt buộc:
1. Thực hiện đầy đủ end-to-end (API, Service, Repository, DTO, Razor Page, Unit Test), không chỉ lập kế hoạch.
2. Tuân thủ kiến trúc phân lớp hiện tại (BusinessObjects <- DataAccess <- Repositories <- Services <- WebAPI <- RazorPagesClient).
3. BẢO VỆ GIAO DIỆN (TASTE SKILL): Khi viết hoặc sửa bất kỳ mã frontend/CSS/Razor Page nào, BẮT BUỘC đọc và tuân thủ bộ Taste Skill cài cục bộ trong `.agents/skills` (design-taste-frontend, high-end-visual-design, minimalist-ui):
   - Sử dụng phong cách Dark Tech UI hiện đại với nền ẩn Ambient Mesh Glow & Dot Matrix Texture.
   - Thẻ hiển thị áp dụng cấu trúc Double-Bezel Hardware (viền mỏng 1px highlight, viền inset shadow, backdrop blur).
   - Tuyệt đối KHÔNG dùng màu đen phẳng (plain black), không dùng gradient tím AI mặc định, không tự thêm emoji rác (ℹ️, 📂).
4. Phân quyền và bảo mật: Kiểm tra JWT token phía server, ngăn chặn IDOR và rò rỉ dữ liệu giữa các User.
5. Kiểm thử & Cập nhật: Chạy build và test thành công trước khi kết thúc; cập nhật checkbox [x] trong Ke-Hoach-Phat-Trien-LinkBox.md chỉ sau khi xác minh chạy tốt.
6. Giữ phạm vi nhỏ nhất, không sửa các phần ngoài yêu cầu.
```