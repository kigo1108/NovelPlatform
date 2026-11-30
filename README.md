# 📖 NovelPlatform — Nền Tảng Đọc Truyện Chữ Trực Tuyến

## Giới thiệu

NovelPlatform là hệ thống **Backend API** cung cấp nền tảng đọc, sáng tác và quản lý truyện chữ trực tuyến. Dự án được xây dựng theo kiến trúc **Clean Architecture** kết hợp **CQRS Pattern**, tối ưu hiệu năng đọc truyện qua **Redis Cache** và đảm bảo tính toàn vẹn dữ liệu tài chính cho hệ thống ví tiền, thanh toán.

Hệ thống phục vụ 3 đối tượng chính:
- **Độc giả (Reader):** Đọc truyện, theo dõi truyện, nhận thông báo chương mới, nạp tiền mua chương VIP.
- **Tác giả (Author):** Đăng truyện, quản lý chương, upload hàng loạt qua file EPUB.
- **Quản trị viên (Admin):** Duyệt truyện/tác giả, quản lý phân quyền, quản lý thể loại.

## Công nghệ sử dụng (Tech Stack)

| Thành phần | Công nghệ |
|:---|:---|
| **Ngôn ngữ & Framework** | C# 12, .NET 10, ASP.NET Core Web API |
| **Kiến trúc** | Clean Architecture, CQRS + MediatR |
| **Database & ORM** | MariaDB / MySQL / TiDB Cloud, Entity Framework Core (Code-First) |
| **Caching** | Redis / Upstash (Cache-Aside Pattern, Distributed Counter — tối ưu polling) |
| **Real-time** | SignalR (In-Memory cho single-instance, hỗ trợ JWT via Query String) |
| **Background Jobs** | Hangfire trên MariaDB/MySQL (Đồng bộ views, hẹn giờ xuất bản, gửi thông báo nền) |
| **Object Storage** | MinIO / Cloudflare R2 — tương thích AWS S3 (tự động SSL cho R2) |
| **Email Service** | Brevo REST API v3 (Xác thực tài khoản, đặt lại mật khẩu) |
| **Thanh toán** | VNPay (IPN Webhook + Return URL Fallback + Idempotency Key) |
| **Validation** | FluentValidation |
| **Auth** | JWT Bearer + Refresh Token + Email Verification |
| **Logging** | Serilog (Console + Rolling File) |
| **Monitoring** | ASP.NET Health Checks (MariaDB, Redis) |
| **Testing** | xUnit, Moq, FluentAssertions |
| **CI/CD** | GitHub Actions (Build + Test tự động) |
| **Containerization** | Docker (Multi-stage build), Docker Compose + `.env` |

## Kiến trúc hệ thống

Dự án tuân thủ **Clean Architecture** — chia thành 4 tầng (layer) riêng biệt. Tầng bên trong không phụ thuộc vào tầng bên ngoài, giúp dễ bảo trì và có thể thay đổi công nghệ (ví dụ: đổi database) mà không ảnh hưởng đến logic nghiệp vụ.

```
src/
├── NovelPlatform.Domain           # Entity, Enum, Interface — không phụ thuộc gì
├── NovelPlatform.Application      # Commands, Queries, Handlers (CQRS) — chứa logic nghiệp vụ
├── NovelPlatform.Infrastructure   # EF Core, Redis, MinIO, VNPay, Hangfire — triển khai cụ thể
└── NovelPlatform.API              # Controllers, Middleware, SignalR Hub — điểm tiếp nhận request

tests/
└── NovelPlatform.Application.Tests  # Unit Tests (xUnit + Moq + FluentAssertions)

.github/workflows/
└── ci.yml                           # GitHub Actions — tự động Build & Test khi push/PR
```

## Tính năng chính

### Quản lý nội dung & Tác nghiệp (Content & Creator Studio)
- CRUD Truyện (Novel) và Chương (Chapter) với quy trình duyệt chặt chẽ (Approve Workflow); hỗ trợ cập nhật metadata chương (tiêu đề, giá xu) mà giữ nguyên nội dung cũ nếu không gửi kèm `Content`
- **Đăng chương hàng loạt (Bulk Operations):**
  - Tự động phân tích, tách và đăng hàng loạt chương qua file **EPUB** hoặc file **TXT** lớn
  - **Bulk Publish / Unpublish:** Xuất bản hoặc thu hồi xuất bản hàng loạt chương (hỗ trợ hẹn giờ xuất bản qua Hangfire)
  - **Bulk Delete:** Xoá chương hàng loạt, tự động tính toán lại số lượng chương (`TotalChapters`) và chương mới nhất (`LatestChapter`)
- **Tối ưu trải nghiệm đọc:**
  - Hỗ trợ điều hướng Reader: API chi tiết chương trả về trạng thái mở khoá (`isUnlocked`), `previousChapterId`, `nextChapterId`
  - Sắp xếp thứ tự chương linh hoạt (`isAscending`: tăng dần / giảm dần)
  - Đặc quyền tác giả: Tác giả được đọc toàn bộ chương VIP của chính tác phẩm mình mà không mất phí
- Tìm kiếm không dấu (unaccented search) và sắp xếp đa chiều (TopViews, TopRating, LatestUpdated, TotalBookmarks)
- URL thân thiện chuẩn SEO bằng **Slug** cho cả Truyện và Tác giả

### Xác thực, Bảo mật & Email Service (Auth & Security)
- **JWT Bearer + Refresh Token** bảo mật cao, loại bỏ fallback secret (bắt buộc cấu hình `Jwt:Secret`)
- **Xác thực Email & Khôi phục mật khẩu (Brevo REST API v3):**
  - Tự động gửi email kích hoạt tài khoản khi đăng ký (`POST /api/v1/auth/verify-email`, `POST /api/v1/auth/resend-verification`) với token có thời hạn 15 phút
  - Luồng Quên mật khẩu & Đặt lại mật khẩu an toàn (`POST /api/v1/auth/forgot-password`, `POST /api/v1/auth/reset-password`)
- **Production Hardening:** Siết chặt CORS theo cấu hình `Cors:AllowedOrigins`, khoá Hangfire Dashboard và Swagger UI ở môi trường Production

### Hiệu năng, Caching & Tối ưu Database
- **Cache-Aside Pattern:** Nội dung chương được cache trên Redis với TTL hợp lý, giảm thiểu tối đa truy vấn xuống database
- **Distributed Counter & Tối ưu Upstash Redis:** Đếm lượt xem thời gian thực bằng lệnh atomic `INCR` của Redis, đồng bộ ngầm xuống MariaDB mỗi 15 phút qua Hangfire; tối ưu `ConnectionMultiplexer` (`ConfigCheckSeconds = 0`, `KeepAlive = 180`) để tiết kiệm quota trên các dịch vụ Redis cloud (như Upstash Free)
- **Tối ưu hóa Database (Indexing):** Đánh Single & Composite Indexes trên các cột tìm kiếm/sắp xếp (`Slug`, `TotalViews`, `CreatedDate`, `NovelId`, `UserId`...), tương thích MariaDB, MySQL 8+ và TiDB Cloud

### Thanh toán & Ví tiền
- Tích hợp cổng thanh toán **VNPay** — tạo link nạp xu và xử lý webhook IPN tự động
- **Return URL Fallback:** Hỗ trợ xử lý cộng xu dự phòng trực tiếp tại `/api/v1/payments/vnpay/return` (kèm Idempotency) trong trường hợp môi trường Sandbox không gọi được IPN webhook, đồng thời redirect kết quả về Frontend
- Chống giao dịch trùng lặp (Double-Spending) bằng **Idempotency Key**
- Mua & mở khoá chương VIP — trừ tiền ví an toàn với **Optimistic Concurrency Control** (`RowVersion`), xử lý xung đột đồng thời khi nhiều request cùng lúc

### Tương tác, Tủ sách & Lịch sử đọc
- **Bình luận 2 cấp (Nested Comments):** Hỗ trợ phản hồi (reply) phân cấp lồng nhau, nạp thông tin người dùng và avatar, phân trang mượt mà
- **Đánh giá & Review:** Đánh giá truyện kèm điểm số 1-5 sao
- **Lịch sử đọc theo truyện (Reading Progress):** Lưu tiến độ đọc chi tiết từng truyện (`/api/v1/reading-histories/novel/{novelId}`), hỗ trợ resume "Đọc tiếp" chính xác
- **Tủ sách (Bookmarks):** Theo dõi/hủy theo dõi truyện, kiểm tra trạng thái bookmark tức thì

### Thông báo Real-time & Background Jobs
- **SignalR Real-time:** Bắn thông báo chương mới đến người theo dõi tức thì qua WebSockets (chạy In-Memory cho single-instance để tiết kiệm kết nối Redis), hỗ trợ xác thực JWT qua URL query parameter
- **Payload tối ưu:** Truyền Notification DTO thay vì Entity, triệt tiêu lỗi vòng lặp tuần tự hoá JSON và tối ưu RAM
- **Background Jobs (Hangfire trên SQL):** Chuyển toàn bộ Hangfire Storage sang **MariaDB / MySQL / TiDB** (dùng `IRecurringJobManager` qua DI) giúp chạy độc lập không phụ thuộc vào Redis; xử lý đồng bộ views, hẹn giờ xuất bản chương, và gửi thông báo tạo truyện mới (`SendNovelCreatedNotificationJob`) bất đồng bộ

### Phân quyền (RBAC) & Quản trị (Admin Portal)
- Hệ thống **Role-Based Access Control** hoàn chỉnh: phân quyền linh hoạt theo Role và Permission
- Quản lý danh sách người dùng phân trang cho Admin
- Quy trình duyệt tác giả, duyệt truyện, quản lý danh mục thể loại (Genres)

### Lưu trữ Cloud & Hạ tầng
- **Cloud Object Storage (MinIO / Cloudflare R2):** Upload/Download/Delete ảnh bìa, avatar và dữ liệu chương qua giao thức tương thích AWS S3; tự động bật SSL khi kết nối với **Cloudflare R2** (`cloudflarestorage.com`)
- **CORS & Middleware tối ưu:** Cấu hình CORS chặt chẽ theo `Cors:AllowedOrigins`, tối ưu pipeline khi chạy trong Docker container hoặc đứng sau Reverse Proxy
- Xử lý lỗi tập trung qua **Global Exception Middleware** (tự động bắt `FluentValidation.ValidationException` trả về mã lỗi `400 Bad Request` tiếng Việt rõ ràng) + Result&lt;T&gt; Pattern

### Logging & Monitoring
- **Serilog:** Ghi log ra Console (có màu) và file tự động xoay theo ngày (`Logs/log-yyyyMMdd.txt`), giữ tối đa 30 ngày
- **Health Checks:** Endpoint `/health` trả về JSON báo cáo tình trạng kết nối MariaDB và Redis theo thời gian thực

### Testing & CI/CD
- **Unit Test** với xUnit + Moq + FluentAssertions, theo pattern AAA (Arrange - Act - Assert)
- **GitHub Actions** tự động chạy Build & Test mỗi khi push hoặc tạo Pull Request vào nhánh `master`
- **Docker** multi-stage build tối ưu dung lượng image, kèm **Docker Compose** để khởi chạy toàn bộ hệ thống (API + MariaDB + Redis + MinIO) bằng 1 lệnh duy nhất

## Yêu cầu cài đặt (Prerequisites)

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [MariaDB](https://mariadb.org/download/) (hoặc MySQL)
- [Redis](https://redis.io/download/) (Windows: có sẵn trong thư mục `mino/redis/`)
- [MinIO](https://min.io/download) (Windows: có sẵn trong thư mục `mino/`)

## Hướng dẫn chạy dự án

**Bước 1:** Clone repository
```bash
git clone https://github.com/<YOUR_GITHUB_USERNAME>/NovelPlatform.git
cd NovelPlatform
```

**Bước 2:** Khởi động Redis và MinIO
```bash
# Chạy script có sẵn (Windows)
start-services.bat
# Chọn [1] để bật cả Redis và MinIO
```

**Bước 3:** Cấu hình biến môi trường & database
- Tạo database MariaDB/MySQL và cập nhật `ConnectionStrings`, `Jwt:Secret` (tối thiểu 32 ký tự), `Cors:AllowedOrigins`, `MinIO` (hoặc Cloudflare R2), `BrevoSettings` và `VNPay` trong `appsettings.json` / User Secrets
- Chạy migration:
```bash
dotnet ef database update --project src/NovelPlatform.Infrastructure --startup-project src/NovelPlatform.API
```

**Bước 4:** Chạy ứng dụng
```bash
dotnet run --project src/NovelPlatform.API
```

**Bước 5:** Mở Swagger UI tại `https://localhost:<port>/swagger` (chỉ bật trong môi trường `Development`)

**Bước 6:** Kiểm tra sức khoẻ hệ thống tại `https://localhost:<port>/health`

### Chạy bằng Docker Compose (Tuỳ chọn)

Nếu không muốn cài MariaDB, Redis, MinIO thủ công, bạn có thể tạo file `.env` từ mẫu `.env.example` và khởi chạy toàn bộ bằng 1 lệnh:

```bash
cp .env.example .env
# Điền các giá trị cấu hình (MYSQL_ROOT_PASSWORD, JWT_SECRET, BREVO_API_KEY, VNPAY_*, CORS_ALLOWED_ORIGIN...)
docker-compose up -d
```

### Thẻ Test Thanh Toán VNPay (Sandbox)

Để kiểm thử luồng nạp xu vào ví trên môi trường **VNPay Sandbox**, sử dụng thông tin thẻ test sau:

| Thông tin | Giá trị |
|:---|:---|
| **Ngân hàng** | `NCB` |
| **Số thẻ** | `9704198526191432198` |
| **Tên chủ thẻ** | `NGUYEN VAN A` |
| **Ngày phát hành** | `07/15` |
| **Mật khẩu OTP** | `123456` |

## Chạy Unit Test

```bash
dotnet test tests/NovelPlatform.Application.Tests
```

## Thống kê dự án

| Metric | Số liệu |
|:---|:---|
| Tổng API Endpoints | **88** |
| Số Controller | **15** |
| MediatR Handlers | **87** |
| FluentValidation Validators | **22** |
| Tổng Entity | **21** |
| Số Migration | **29** |
| Tổng file code C# | **479 files** |
| Tổng dòng code C# | **~34,000 lines** |

## Liên hệ

- **Tên:** [Lê Phương Nam]
- **Email:** [kigo0108@gmail.com]
- **GitHub:** [https://github.com/kigo1108]
