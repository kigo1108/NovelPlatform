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
| **Database & ORM** | MariaDB, Entity Framework Core (Code-First) |
| **Caching** | Redis (Cache-Aside Pattern, Distributed Counter) |
| **Real-time** | SignalR + Redis Backplane |
| **Background Jobs** | Hangfire (Đồng bộ views, hẹn giờ xuất bản) |
| **Object Storage** | MinIO — tương thích AWS S3 |
| **Thanh toán** | VNPay (IPN Webhook + Idempotency Key) |
| **Validation** | FluentValidation |
| **Auth** | JWT Bearer + Refresh Token |
| **Logging** | Serilog (Console + Rolling File) |
| **Monitoring** | ASP.NET Health Checks (MariaDB, Redis) |
| **Testing** | xUnit, Moq, FluentAssertions |
| **CI/CD** | GitHub Actions (Build + Test tự động) |
| **Containerization** | Docker (Multi-stage build), Docker Compose |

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

### Quản lý nội dung
- CRUD Truyện (Novel) và Chương (Chapter) với quy trình duyệt (Approve Workflow)
- Upload chương hàng loạt bằng file **EPUB** (tự động parse, tách chương)
- Hẹn giờ xuất bản chương bằng **Hangfire Background Job**
- Tìm kiếm không dấu (unaccented search) và sắp xếp đa chiều (TopViews, TopRating, LatestUpdated...)
- URL thân thiện SEO bằng **Slug**

### Hiệu năng & Caching
- **Cache-Aside Pattern:** Nội dung chương được cache lên Redis, tránh gọi database mỗi khi có người đọc
- **Distributed Counter:** Lượt xem được đếm trên Redis bằng lệnh INCR, sau đó Hangfire đồng bộ xuống database mỗi 15 phút

### Thanh toán & Ví tiền
- Tích hợp **VNPay** — tạo link thanh toán nạp tiền và xử lý webhook (IPN callback)
- Chống giao dịch trùng lặp (Double-Spending) bằng **Idempotency Key**
- Mua/mở khoá chương VIP — trừ tiền ví với **Optimistic Concurrency** (RowVersion) đảm bảo an toàn khi nhiều request đồng thời

### Thông báo Real-time
- **SignalR** gửi thông báo chương mới đến người theo dõi truyện ngay lập tức (không cần refresh trang)
- Hỗ trợ **Redis Backplane** để hoạt động đúng khi triển khai trên nhiều server

### Phân quyền (RBAC)
- Hệ thống **Role-Based Access Control** hoàn chỉnh với quản lý Role và Permission
- Admin có thể tạo Role, gán/gỡ Permission cho Role và User

### Khác
- Upload/Download file qua **MinIO** (S3-compatible Object Storage)
- Theo dõi truyện (Bookmark), Lịch sử đọc, Đánh giá (Review), Bình luận (Comment)
- Xử lý lỗi tập trung qua **Global Exception Middleware** + Result&lt;T&gt; Pattern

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

**Bước 3:** Cấu hình database
- Tạo database MariaDB và cập nhật connection string trong `appsettings.json`
- Chạy migration:
```bash
dotnet ef database update --project src/NovelPlatform.Infrastructure --startup-project src/NovelPlatform.API
```

**Bước 4:** Chạy ứng dụng
```bash
dotnet run --project src/NovelPlatform.API
```

**Bước 5:** Mở Swagger UI tại `https://localhost:<port>/swagger` để khám phá API

**Bước 6:** Kiểm tra sức khoẻ hệ thống tại `https://localhost:<port>/health`

### Chạy bằng Docker Compose (Tuỳ chọn)

Nếu không muốn cài MariaDB, Redis, MinIO thủ công, bạn có thể khởi chạy toàn bộ bằng 1 lệnh:

```bash
docker-compose up -d
```

## Chạy Unit Test

```bash
dotnet test tests/NovelPlatform.Application.Tests
```

## Thống kê dự án

| Metric | Số liệu |
|:---|:---|
| Tổng API Endpoints | **68+** |
| Tổng Entity | **21** |
| Tổng dòng code C# | **~30,000** |
| Số Migration | **28** |
| MediatR Handlers | **57+** |
| FluentValidation Validators | **17** |

## Liên hệ

- **Tên:** [Lê Phương Nam]
- **Email:** [kigo0108@gmail.com]
- **GitHub:** [https://github.com/kigo1108]
