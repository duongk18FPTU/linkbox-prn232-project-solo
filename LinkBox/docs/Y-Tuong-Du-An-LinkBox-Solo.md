Ý TƯỞNG DỰ ÁN CUỐI KỲ: LINKBOX

HỆ THỐNG TỔNG HỢP, QUẢN LÝ VÀ CHIA SẺ LIÊN KẾT NỘI DUNG ĐA NỀN TẢNG

Công nghệ sử dụng: ASP.NET Core Web API + Razor Pages + EF Core + SQL Server
Cơ chế bảo mật: Xác thực bằng mã hóa Token (JWT)
Nhân sự thực hiện: 01 thành viên (Solo Developer)

1. Bối cảnh & Lý do chọn đề tài

Trong quá trình lướt các mạng xã hội như YouTube, TikTok, Facebook, Instagram, lập trình viên

và người dùng nói chung thường vô tình bắt gặp rất nhiều video hay, bài viết bổ ích hoặc mẹo vặt

cuộc sống. Tuy nhiên, khi cần xem lại, họ thường mất rất nhiều thời gian để tìm kiếm vì không nhớ

rõ mình đã lưu nó ở nền tảng nào.

LinkBox ra đời nhằm giải quyết triệt để bài toán này. Đây là một chiếc hộp thần kỳ giúp cá nhân

gom tất cả các liên kết hay ho từ mọi mạng xã hội về một nơi duy nhất, phân loại thông minh theo

từng lĩnh vực để tìm kiếm lại chỉ trong vài giây.

2. Các tính năng cốt lõi (Giai đoạn 1)

2.1. Lưu trữ và Nhận diện liên kết tự động

•

Thao tác nhanh: Người dùng chỉ cần dán đường link (URL) từ TikTok, Facebook, Instagram

hoặc YouTube vào hệ thống, tự điền tiêu đề và ghi chú theo ý mình.

•

Nhận diện thông minh: Hệ thống tự động nhận biết link đó thuộc nền tảng nào để gắn logo

thương hiệu tương ứng. Riêng với link YouTube, hệ thống tự động lấy ảnh đại diện (Thumbnail)

của video đó để hiển thị mà người dùng không cần tải ảnh lên.

•

Phân loại khoa học: Người dùng có thể tạo ra các danh mục (ví dụ: Học lập trình, Mẹo nấu ăn,

Bài tập Gym) và gắn các thẻ Tag nhanh để dễ tìm kiếm chéo sau này.

2.2. Trình xem tại chỗ (Embed Engine)

•

Để tăng sự tiện lợi, khi người dùng bấm vào một liên kết đã lưu, một cửa sổ xem nhanh sẽ hiện

lên ngay trên màn hình.

•

Nếu là video YouTube hoặc TikTok, người dùng có thể xem trực tiếp video đó chạy ngay trên

LinkBox mà không bị chuyển hướng hoặc phải mở tab mới sang ứng dụng khác.

Đồ án LinkBox - Solo Developer

Trang 1

3. Các tính năng nâng cao (Tạo điểm nhấn đồ án)

3.1. Quản lý Đa người dùng & Quyền riêng tư

Hệ thống yêu cầu đăng ký/đăng nhập để sử dụng. Sử dụng công nghệ JWT để bảo vệ an toàn và

phân quyền cho tài khoản cá nhân. Khi lưu một liên kết, người dùng có quyền chọn:

•

Chế độ Riêng tư (Private): Chỉ một mình chủ tài khoản nhìn thấy và quản lý.

•

Chế độ Công khai (Public): Đưa liên kết này lên Trang khám phá cộng đồng. Những người

dùng khác trong hệ thống có thể vào xem, thả tim hoặc bấm nút Sao chép (Clone) để lưu liên

kết đó về hộp tài khoản cá nhân của họ.

3.2. Bộ sưu tập Nhóm (Collaborative Shared Boxes)

Tính năng hỗ trợ làm việc nhóm hoặc chia sẻ tài liệu với bạn bè. Người dùng có thể tạo ra một thư

mục chung (ví dụ: "Tài liệu ôn thi .NET") rồi nhập email để mời bạn bè tham gia. Tất cả các thành

viên được mời đều có quyền cùng đóng góp, thêm hoặc xóa các đường link trong thư mục chung

đó.

3.3. Dashboard Thống kê trực quan

Một trang tổng quan hiển thị các biểu đồ số liệu sinh động cho người dùng biết: Nền tảng nào họ

đang lưu nhiều nhất (YouTube hay TikTok), tần suất lưu link theo từng ngày trong tuần, và danh

mục chủ đề nào đang là xu hướng được lưu nhiều nhất trên hệ thống.

3.4. Tiện ích mở rộng trên trình duyệt (Bookmarklet)

Một nút bấm thông minh được người dùng cài sẵn trên thanh Dấu trang (Bookmark Bar) của

Chrome/Edge. Khi đang lướt TikTok hay YouTube trên máy tính và thấy một video hay, họ chỉ cần

bấm vào nút này, trình duyệt sẽ tự động bắt link video đó và dẫn thẳng về trang thêm mới của

LinkBox để lưu lại ngay lập tức.

4. Kế hoạch triển khai 14 ngày (Solo Developer)

Do thực hiện dự án một mình, lộ trình được thiết kế cuốn chiếu dứt điểm theo từng khối tính năng

để luôn đảm bảo tiến độ:

Đồ án LinkBox - Solo Developer

Trang 2

Thời gian

Nội dung công việc chi tiết

Ngày 1 - 4

Thiết lập & Bảo mật:

Khởi tạo cấu trúc dự án (Web API và Razor Pages). Thiết kế cơ sở dữ liệu nền tảng

và hoàn thiện trọn vẹn tính năng Đăng ký/Đăng nhập bảo mật bằng JWT cơ bản.

Ngày 5 - 8

Lõi chức năng cá nhân:

Xây dựng giao diện quản lý link cá nhân dưới dạng lưới (Card Grid). Lập trình logic

tự động nhận diện nền tảng, tự lấy ảnh thumbnail YouTube và xử lý trình xem

video trực tiếp tại chỗ qua mã nhúng (Iframe).

Ngày 9 - 11

Cộng đồng & Đội nhóm:

Phát triển trang Khám phá công khai của toàn hệ thống (tính năng tương tác thả

tim, sao chép link về kho riêng) và xây dựng logic quản lý thư mục dùng chung cho

nhóm bạn bè.

Ngày 12 - 14

Tối ưu & Thống kê:

Tích hợp thư viện biểu đồ hiển thị xu hướng dữ liệu trên Dashboard, viết đoạn mã

tiện ích Bookmarklet cho trình duyệt. Rà soát giao diện mượt mà trên cả điện

thoại, máy tính và hoàn thiện tài liệu báo cáo.

📌 Chiến lược triển khai hiệu quả

Tài liệu này tập trung hoàn toàn vào ý tưởng giải quyết bài toán thực tế và trải nghiệm người dùng.

Việc phân bổ thời gian cuốn chiếu giúp bạn kiểm soát tốt các tính năng cốt lõi trước khi mở rộng sang

các phần nâng cao, đảm bảo nộp bài đúng hạn với chất lượng tốt nhất.

Đồ án LinkBox - Solo Developer

Trang 3

