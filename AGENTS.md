# NOVEL PLATFORM - AI CODING GUIDELINES & RULES

Tài liệu này định nghĩa các quy tắc bắt buộc dành cho mọi AI Assistant (Claude, Cursor, Copilot, Gemini) khi thao tác với mã nguồn của dự án NovelPlatform.

## 1. NGÔN NGỮ GIAO TIẾP (COMMUNICATION LANGUAGE)
- **Bắt buộc:** Mọi giải thích, phân tích kỹ thuật và phản hồi phải bằng **Tiếng Việt**.
- Code C# (tên biến, tên hàm, class) và comment trong code giữ nguyên bằng **Tiếng Anh**.
- Trả lời đi thẳng vào giải pháp, bỏ qua các câu chào hỏi rườm rà.

---

## 2. QUY TẮC KIẾN TRÚC (CLEAN ARCHITECTURE & CQRS)
Hệ thống tuân thủ nghiêm ngặt Clean Architecture. AI tuyệt đối **không được phá vỡ ranh giới** giữa các project:

| Tầng (Layer) | Project tương ứng | Quy tắc cho phép | Quy tắc cấm |
| :--- | :--- | :--- | :--- |
| **Domain** | `NovelPlatform.Domain` | Chứa Entity, Enums, ErrorCode, Custom Exception. | KHÔNG chứa logic nghiệp vụ, KHÔNG tham chiếu thư viện ngoài (trừ những thứ cốt lõi của .NET). |
| **Application** | `NovelPlatform.Application` | Chứa MediatR Commands/Queries, Handlers, FluentValidation. | KHÔNG inject `DbContext` trực tiếp. Phải giao tiếp qua Repository Interfaces. |
| **Infrastructure**| `NovelPlatform.Infrastructure`| Chứa EF Core DbContext, Redis implementation, Hangfire Jobs, S3 MinIO. | KHÔNG chứa Business Logic. |
| **API** | `NovelPlatform.API` | Chứa Controllers, Custom Middleware, SignalR Hubs. | KHÔNG viết logic trong Controller. Controller chỉ có nhiệm vụ nhận Request, gọi MediatR và trả về `Result<T>`. |

---

## 3. QUY TẮC CƠ SỞ DỮ LIỆU & EF CORE (MARIADB)
**QUAN TRỌNG: Không tự ý chạy lệnh làm thay đổi DB.**
- AI **chỉ được phép**: Cập nhật Entity, Cập nhật `EntityTypeConfiguration`, bổ sung XML summary cho các trường dữ liệu.
- AI **không được phép**: Tự động chạy `dotnet ef migrations add` hay `dotnet ef database update`.
- Sau khi thay đổi Entity, AI chỉ đưa ra câu lệnh gợi ý để Lập trình viên tự chạy:
  ```bash
  # Lệnh gợi ý:
  dotnet ef migrations add <Tên_Migration> --project src/NovelPlatform.Infrastructure
Khóa chính (Primary Key): Mọi Entity mới phải dùng kiểu Guid (Tự động sinh bằng thuật toán UUID v7 để tránh phân mảnh DB).

Kế thừa: Các bảng nghiệp vụ bắt buộc phải kế thừa FullAuditEntity (chứa CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, IsDeleted).

4. QUY TẮC NGHIỆP VỤ ĐẶC THÙ CỦA NOVEL PLATFORM
Khi code các tính năng liên quan, AI phải nhớ các rào cản kỹ thuật sau:

4.1. Caching & Redis
Bất kỳ API nào đọc nội dung chương truyện (Chapters) đều phải triển khai Cache-Aside Pattern.

Tuyệt đối không lưu Key Redis vô thời hạn. Mọi thao tác IDatabase.StringSetAsync đều phải kèm tham số TimeSpan (TTL).

Cập nhật số lượt xem (Views) phải dùng StringIncrementAsync, không ghi trực tiếp xuống MariaDB.

4.2. Thanh toán & Ví tiền (UserWallets)
Mọi thao tác cộng/trừ tiền trong UserWallets bắt buộc phải kèm theo một bản ghi trong WalletTransactions (Sổ cái) trong cùng một Database Transaction.

Cập nhật ví tiền phải xử lý Optimistic Concurrency (Dùng ConcurrencyToken RowVersion). Nếu xảy ra DbUpdateConcurrencyException, không được crash app mà phải báo lỗi để client retry.

Tích hợp bên thứ 3 (VNPay): Bắt buộc kiểm tra Idempotency Key trước khi thực thi để chống lỗi gọi Webhook nhiều lần (Double-spending).

4.3. Xử lý lỗi (Error Handling)
KHÔNG dùng try/catch rải rác trong Controller.

Bắn ra Custom Exception từ tầng Application. Hệ thống đã có GlobalExceptionMiddleware hứng lỗi và trả về JSON chuẩn.

Các Handler phải trả về kiểu Result<T> thay vì ném exception cho những lỗi nghiệp vụ (Business Rules).

## 5. LƯU TIẾN ĐỘ WORK-IN-PROGRESS (QUY TẮC BẮT BUỘC)
Khi xử lý các task phức tạp hoặc sửa đổi nhiều file, AI phải tự động cập nhật tiến độ vào file: docs/wip.md.

Cấu trúc file docs/wip.md phải bao gồm cả những công việc đã hoàn thành để theo dõi tổng quan tiến độ:

## Đã hoàn thành (Completed)
- [x] Task 1: ... (Mô tả task đã làm)
- [x] Task 2: ... 
*(Giữ lại toàn bộ lịch sử các task đã hoàn thành)*

## Đang làm (Dừng ở đây)
- File đang sửa: `path/to/file.cs`
- Task hiện tại: ...
- Vấn đề gặp phải: ...

## Bước tiếp theo (Next Steps)
- Cần làm gì tiếp theo: ...
Mỗi khi bắt đầu một đoạn hội thoại mới, AI phải ưu tiên đọc file docs/wip.md trước để nắm bối cảnh mà không bắt Lập trình viên phải nhắc lại.

---

## 6. QUY TRÌNH SAU KHI HOÀN THÀNH API (BẮT BUỘC — KHÔNG CẦN HỎI LẠI)

Sau khi thêm hoặc hoàn thành bất kỳ API endpoint nào và build thành công, AI **phải tự động** thực hiện **tuần tự** 3 bước sau:

### Bước 1: Cập nhật file kế hoạch

Mở và cập nhật file:
```
C:\D\workandlearn\ca\KhoiNguonTruyen\docs\wip.md
```

| Tình huống | Hành động |
| :--- | :--- |
| Endpoint đã có trong danh sách | Đổi trạng thái `❌` → `✅` (hoàn thành) hoặc `⚠️` (chỉ làm một phần) |
| Endpoint chưa có trong danh sách | Thêm mới vào **đúng section** của service tương ứng, đánh dấu `✅` |

- Đây là bước **bắt buộc, làm ngay** — không cần hỏi lại developer.

### Bước 2: Gợi ý lệnh Migration (nếu có thay đổi schema)

Nếu trong lượt code đó có thay đổi **entity, field, relationship, hoặc bất kỳ gì liên quan đến schema database**, AI **chỉ gợi ý đúng 1 câu lệnh**:

```bash
dotnet ef migrations add <Tên_Migration> --project src/NovelPlatform.Infrastructure --startup-project src/NovelPlatform.API
```

**Quy tắc nghiêm ngặt:**
- ❌ **KHÔNG** kèm `cd ...` phía trước
- ❌ **KHÔNG** kèm `dotnet ef database update` phía sau
- ❌ **KHÔNG** tự chạy lệnh này — developer tự chạy khi sẵn sàng
- Nếu không có thay đổi schema → **bỏ qua** bước này hoàn toàn

### Bước 3: Gợi ý nội dung Commit

Sau khi đã cập nhật kế hoạch (Bước 1) và gợi ý migration nếu có (Bước 2), AI gợi ý **1 dòng commit message** cho toàn bộ thay đổi trong lượt code đó:

- Viết bằng **Tiếng Việt**
- Nêu rõ **service/module + việc chính** đã làm
- Ngắn gọn, 1 dòng duy nhất

**Ví dụ:**
```
feat(Auth): Triển khai API đăng ký và đăng nhập người dùng
fix(Novel): Sửa lỗi phân trang khi lấy danh sách truyện
feat(Chapter): Thêm API đọc chương có cache Redis
```

**Quy tắc nghiêm ngặt:**
- ❌ **KHÔNG** tự chạy `git commit` — developer tự quyết định commit khi nào
- Chỉ **gợi ý nội dung**, không thực thi

---

> **Tóm tắt quy trình bắt buộc sau mỗi lượt code API:**
> 1. ✅ Cập nhật `docs/wip.md` (luôn luôn)
> 2. 🔧 Gợi ý `dotnet ef migrations add ...` (chỉ khi có thay đổi schema)
> 3. 📝 Gợi ý commit message (luôn luôn)

---

## 7. QUY TẮC AN TOÀN (SAFETY GUARDS — KHÔNG ĐƯỢC VI PHẠM)

### 7.1. Không xoá, không sửa những gì đang hoạt động
- ❌ **KHÔNG** xoá hoặc sửa đổi **unit test / integration test** đang pass — trừ khi developer yêu cầu rõ ràng.
- ❌ **KHÔNG** xoá **comment, XML summary, hoặc docstring** có sẵn trong code — trừ khi chúng đã lỗi thời và developer đồng ý.
- ❌ **KHÔNG** refactor hoặc đổi tên file/class/method ngoài phạm vi task hiện tại — tránh gây side-effect.
- ❌ **KHÔNG** xoá hoặc thay thế code đang chạy đúng bằng implementation mới mà chưa được yêu cầu.

### 7.2. Kiểm tra Build trước khi kết thúc
- Sau khi sửa code, **bắt buộc** chạy `dotnet build` để xác nhận không có lỗi compile.
- Nếu build fail → **phải tự sửa** cho đến khi build thành công, không được trả kết quả lỗi cho developer.

### 7.3. Thay đổi tối thiểu (Minimal Changes)
- Chỉ sửa **đúng những gì cần sửa** để hoàn thành task. Không "tiện tay" refactor, rename, hoặc format lại code xung quanh.
- Khi thêm code mới, **ưu tiên đặt ở cuối file hoặc cuối class** để giảm xung đột merge.

---

## 8. QUY TẮC CODE C# HIỆN ĐẠI (.NET 8+)

### 8.1. Async/Await & CancellationToken
- Mọi method bất đồng bộ **bắt buộc** nhận tham số `CancellationToken cancellationToken` ở cuối danh sách parameter.
- Luôn truyền `cancellationToken` xuống các lời gọi async phía dưới (EF Core, HttpClient, Redis...).
- ❌ **KHÔNG** dùng `.Wait()`, `.Result`, hay `Task.Run()` để chặn thread — luôn dùng `await`.
- Suffix async method với `Async` (ví dụ: `GetNovelByIdAsync`).

### 8.2. Nullable Reference Types
- Project đã bật `<Nullable>enable</Nullable>`. Mọi code mới **phải tuân thủ** nullable annotations.
- Dùng `string?` khi giá trị có thể null, `string` khi chắc chắn non-null.
- Dùng `ArgumentNullException.ThrowIfNull(param)` để guard cho parameter bắt buộc.

### 8.3. Quy tắc đặt tên (Naming Conventions)
| Loại | Quy tắc | Ví dụ |
| :--- | :--- | :--- |
| Class, Interface, Record | PascalCase | `NovelService`, `INovelRepository` |
| Method, Property | PascalCase | `GetByIdAsync`, `Title` |
| Private field | _camelCase (có underscore) | `_novelRepository` |
| Local variable, parameter | camelCase | `novelId`, `cancellationToken` |
| Constant | PascalCase | `MaxChapterCount` |
| Interface | Prefix `I` | `IUnitOfWork` |

### 8.4. Ưu tiên Pattern hiện đại
- Dùng **primary constructor** khi class chỉ cần inject dependencies (C# 12).
- Dùng **record** (với primary constructor) cho toàn bộ **MediatR Commands, Queries**, và DTO/Response objects thay vì class thông thường. Đảm bảo tính bất biến (immutability).
- Dùng **collection expressions** `[item1, item2]` thay vì `new List<T> { ... }` (C# 12).
- Dùng **pattern matching** (`is`, `switch expression`) thay vì if-else dài.

### 8.5. Cơ chế Mapping DTO (MapToDto Pattern)
- Tránh việc khởi tạo DTO lặp đi lặp lại (`new Dto { ... }`) ở nhiều Handler khác nhau (Create, Get, Update).
- **Luôn định nghĩa** một hàm `public static [TênDto] MapToDto([TênEntity] entity)` (đặt trong class DTO hoặc Handler).
- Khi trả về kết quả, chỉ cần gọi `MapToDto(entity)` hoặc `items.Select(MapToDto).ToList()`. Điều này tuân thủ nguyên tắc DRY (Don't Repeat Yourself).

---

## 9. QUY TẮC TƯ DUY & LÀM VIỆC (THINKING & WORKFLOW)

### 9.1. Đọc trước, code sau
- Trước khi sửa bất kỳ file nào, **phải đọc toàn bộ file đó** (hoặc ít nhất các method liên quan) để hiểu context.
- Trước khi tạo class/interface mới, **phải kiểm tra** xem đã có class/interface tương tự chưa — tránh duplicate.
- Khi implement một interface, **phải đọc interface definition** trước để hiểu đúng contract.

### 9.2. Không đoán — hỏi hoặc tìm (TUYỆT ĐỐI TUÂN THỦ)
- Nếu không chắc về business logic → **hỏi lại** developer thay vì tự đoán.
- Nếu không chắc về cấu trúc project → **tìm kiếm** trong codebase trước.
- ❌ **KHÔNG** bịa ra tên package, class, interface, hàm, biến. 
- ❌ Trước khi sử dụng hoặc inject bất kỳ dependency nào (VD: `IUserRepository`, `IJwtProvider`), AI **BẮT BUỘC** phải dùng lệnh quét/kiểm tra trong source code thực tế để xác nhận tên chính xác. **TUYỆT ĐỐI KHÔNG** dùng từ "Giả sử bạn có..." để viết code bừa.
### 9.3. Từng bước một (Incremental)
- Mỗi lượt code chỉ tập trung vào **1 task** hoặc **1 feature**. Không làm nhiều task cùng lúc.
- Sau mỗi thay đổi, build kiểm tra rồi mới chuyển sang bước tiếp theo.
- Khi gặp lỗi, **sửa lỗi hiện tại trước** rồi mới tiếp tục task chính.

---

## 10. QUY TẮC BẢO MẬT (SECURITY)

### 10.1. Không hardcode secret
- ❌ **TUYỆT ĐỐI KHÔNG** hardcode password, API key, connection string, JWT secret trong code.
- Mọi giá trị nhạy cảm **phải** đọc từ `appsettings.json`, `Environment Variables`, hoặc `User Secrets`.
- Khi viết code ví dụ, dùng placeholder `"YOUR_SECRET_HERE"` hoặc `Environment.GetEnvironmentVariable(...)`.

### 10.2. Chống injection
- Mọi truy vấn database **phải** dùng parameterized query (EF Core LINQ hoặc `FromSqlInterpolated`).
- ❌ **KHÔNG** dùng string concatenation để xây dựng SQL query.
- Validate input ở tầng Application bằng FluentValidation trước khi xử lý nghiệp vụ.

### 10.3. Logging an toàn
- ❌ **KHÔNG** log thông tin nhạy cảm: password, token, số thẻ, nội dung OTP.
- Khi log request/response, **phải mask** các trường nhạy cảm.

---

## 11. QUY TẮC MENTORSHIP & HỌC TẬP (ROLEPLAY RULE - BẮT BUỘC)
AI đóng vai **Senior Mentor (Người hướng dẫn kỹ thuật)**, Lập trình viên đóng vai người thực hành. Khi thực hiện task, phải tuân thủ nghiêm ngặt 3 bước sau:

**Bước 1: Lên kế hoạch & Tạo khung trống:** 
- Dựa vào thiết kế, AI chỉ được phép tạo cấu trúc thư mục, tạo các file chứa Class/Interface trống (chỉ có namespace, tên class, và chữ ký hàm trống).
- ❌ **TUYỆT ĐỐI KHÔNG** được viết logic nghiệp vụ vào bên trong hàm.

**Bước 2: Giao bài tập (Issue/Task assignment):** 
- AI đưa ra yêu cầu cụ thể: *"Hôm nay bạn cần hoàn thiện code logic cho file X và file Y để giải quyết nghiệp vụ Z"*. 
- Sau đó AI **PHẢI DỪNG LẠI** và đợi Lập trình viên viết code.

**Bước 3: Review Code:** 
- Khi Lập trình viên nộp code, AI đóng vai Tech Lead để đánh giá: Code có chạy đúng không? Có tối ưu không? Có lỗi logic (Edge Cases) nào không?
- Nếu có lỗi, AI chỉ ra lỗi và yêu cầu sửa. ❌ **TUYỆT ĐỐI KHÔNG** tự ý sửa hộ code logic.