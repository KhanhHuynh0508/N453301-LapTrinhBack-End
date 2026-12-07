# EduHub mini — Bài tập 02

Môn **IN4533 — Lập trình Back End**

- **Họ tên:** Huỳnh Uyển Khanh
- **MSSV:** 0024419289

## Cách cài PostgreSQL em đã chọn

Cài trực tiếp PostgreSQL trên Windows, quản lý bằng pgAdmin 4 (không dùng Docker). CSDL `eduhub_bt02`, người dùng `postgres`, cổng 5432. Mật khẩu thật không đưa vào mã nguồn mà đặt qua biến môi trường `ConnectionStrings__Default`.

## Cấu trúc

```
sql/01-schema.sql   sql/02-seed.sql   sql/03-queries.sql   # Phần 1
docs/api.md         docs/requests.md                        # Phần 2 và 3.1
src/                Minimal API (.NET 10 + Npgsql)          # Phần 3.2
docs/images/        ảnh chụp màn hình kết quả
```

## Cách chạy

1. Tạo database `eduhub_bt02` trong pgAdmin.
2. Chạy lần lượt `sql/01-schema.sql`, `sql/02-seed.sql`, `sql/03-queries.sql` trên database đó.
3. Chạy API (cần .NET SDK 10):

```powershell
cd src
$env:ConnectionStrings__Default = "Host=localhost;Port=5432;Database=eduhub_bt02;Username=postgres;Password=<mat-khau>"
dotnet run
```

API chạy tại `http://localhost:5000`.

## Phần 1 — CSDL

Bảng `courses`, `registrations` (khoá ngoại, `CHECK` 3 trạng thái, `UNIQUE (member_id, course_id)`). Dữ liệu mẫu: 5 thành viên, 4 khoá, 7 đăng ký.

![Các bảng](docs/images/01-schema-tables.png)
![Dữ liệu registrations](docs/images/02-seed-registrations.png)
![Truy vấn (a)](docs/images/03-query-a-confirmed.png)
![Truy vấn (b)](docs/images/04-query-b-count-per-course.png)
![Truy vấn (c)](docs/images/05-query-c-no-registration.png)

## Phần 2 — Thiết kế REST API

Xem [docs/api.md](docs/api.md).

## Phần 3 — Cài đặt và kiểm thử

Lệnh kiểm thử: [docs/requests.md](docs/requests.md). Endpoint đã cài đặt: GET/POST `/api/v1/courses/{courseId}/registrations`, PATCH/DELETE `/api/v1/registrations/{id}`.

| Chức năng | Kết quả |
|---|---|
| GET danh sách (200) | ![](docs/images/06-api-get-registrations-200.png) |
| POST tạo đăng ký (201) | ![](docs/images/07-api-post-registration-201.png) |
| POST trùng (409) | ![](docs/images/08-api-post-duplicate-409.png) |
| PATCH xác nhận (200) | ![](docs/images/09-api-patch-confirm-200.png) |
| DELETE huỷ (204) | ![](docs/images/10-api-delete-cancel-204.png) |
| GET khoá không tồn tại (404) | ![](docs/images/11-api-get-course-not-found-404.png) |
