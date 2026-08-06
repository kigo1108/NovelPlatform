# TECHNICAL DEBTS & IMPROVEMENT PLAN
Tài liệu này ghi chú lại những khoản nợ kỹ thuật (Technical Debts), rủi ro kiến trúc và những điểm cần cải thiện trong tương lai để dự án đạt chuẩn thực tế và hoàn thiện hơn khi trình bày trong CV/Phỏng vấn.

## 1. RỦI RO KIẾN THỨC BỀN VỮNG (Phòng thủ khi phỏng vấn)
Do dự án áp dụng nhiều Pattern và công nghệ phức tạp, cần đảm bảo nắm vững gốc rễ (Under the hood) của các vấn đề sau thay vì chỉ biết cách dùng:
- **Tại sao lại chọn Clean Architecture & CQRS (MediatR)?** Trade-off của nó là gì? (Ví dụ: Nhiều boilerplate code, tốn thời gian setup ban đầu nhưng bù lại dễ test, dễ maintain mở rộng về sau).
- **UUID v7 vs UUID v4:** Tại sao lại dùng UUID v7 làm khóa chính? (Giải thích: UUID v7 có chứa timestamp giúp chèn dữ liệu tuần tự, giảm phân mảnh Index của B-Tree trên MariaDB so với v4 ngẫu nhiên hoàn toàn).
- **Redlock (Distributed Lock):** Cơ chế hoạt động như thế nào trong bài toán chống Cache Stampede? Điều gì xảy ra nếu 1 node Redis bị sập trong lúc đang giữ Lock?
- **Optimistic Concurrency:** Tại sao lại dùng `RowVersion/Timestamp` cho bảng Wallet? Khi văng lỗi `DbUpdateConcurrencyException`, chiến lược xử lý (Retry strategy) là gì? Tại sao không dùng Pessimistic Lock (Lock ngay trên DB)?
- **Idempotency Key trong tích hợp thanh toán:** Nguyên lý hoạt động để chặn Double-Spending từ Webhook VNPay.

## 2. CÁC MẢNG CÒN THIẾU CẦN BỔ SUNG (Technical Improvements)

### A. Observability (Logging & Monitoring) - 🔴 Ưu tiên Cao
Hệ thống hiện tại xử lý giao dịch tài chính (Wallet, Payment) nhưng thiếu cơ chế tracking lịch sử hệ thống và lỗi.
- **Action:** Tích hợp **Serilog** để ghi log có cấu trúc (Structured Logging).
- **Mục tiêu:** Log lại mọi Exception, luồng chạy của Webhook VNPay và các transaction liên quan đến ví tiền. (Tương lai có thể cắm thêm Seq hoặc Elasticsearch để tra cứu).

### B. Security & Authentication - 🟡 Ưu tiên Trung bình
- Hệ thống có RBAC nhưng cần hoàn thiện luồng xác thực thực tế hơn.
- **Action 1:** Triển khai **Refresh Token** (Tránh việc user phải login lại liên tục khi Access Token hết hạn).
- **Action 2:** Bổ sung **Rate Limiting** (Giới hạn số lần gọi API) cho các Endpoint nhạy cảm (Login, Register, Thanh toán) để chống Brute-force và DDoS.

### C. DevOps & CI/CD - 🟡 Ưu tiên Trung bình
- Quá trình deploy và test đang làm thủ công.
- **Action:** Viết script **GitHub Actions** (hoặc GitLab CI) để tự động chạy Unit Test, tự động Build và Check mã nguồn mỗi khi có Pull Request mới.

### D. Testing & Quality Assurance - 🟢 Ưu tiên Thấp (Làm sau cùng)
- **Action:** Viết thêm Unit Test cho các Handler phức tạp (đặc biệt là `TopUpWallet`, `UnlockChapter`) và Integration Test bằng `Testcontainers`. Mục tiêu coverage đạt mức chấp nhận được (khoảng 60-70% các service quan trọng).

## 3. LỜI KHUYÊN PHÁT TRIỂN TIẾP THEO
- **Đừng vội thêm công nghệ mới (Message Queue như RabbitMQ/Kafka, Elasticsearch...):** Hệ thống đã đủ độ phức tạp. Thêm vào mà không hiểu hoặc không giải quyết bài toán thực tế sẽ trở thành điểm trừ lớn.
- **Tập trung làm mượt luồng hiện tại:** Hoàn tất Hangfire (Sprint 5) cho các job chạy ngầm thật trơn tru, xử lý triệt để lỗi khi Job bị fail (Fault tolerance).
- **Refactor Code:** Dành thời gian đọc lại code, dọn dẹp các đoạn hardcode, tối ưu lại query EF Core (dùng `AsNoTracking` khi read-only, hạn chế N+1 query).

---
*Ghi chú: Hãy mở file này ra xem lại định kỳ, pick từng task nhỏ trong phần 2 để làm mỗi cuối tuần để hoàn thiện dần hệ thống.*
