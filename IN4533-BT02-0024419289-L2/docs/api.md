# Thiết kế REST API — registrations

Quy ước: URI dùng danh từ số nhiều, không chứa động từ; có phiên bản `/api/v1`; thông tin lỗi theo Problem Details (RFC 9457, `application/problem+json`).

| Chức năng | Method | URI | Mã thành công | Mã lỗi có thể gặp |
|---|---|---|---|---|
| Xem danh sách đăng ký của một khoá học | GET | `/api/v1/courses/{courseId}/registrations` | 200 OK | 404 (khoá học không tồn tại) |
| Tạo đăng ký | POST | `/api/v1/courses/{courseId}/registrations` | 201 Created (kèm header `Location`) | 400 (thiếu/sai `memberId`), 404 (khoá học hoặc thành viên không tồn tại), 409 (thành viên đã đăng ký khoá này) |
| Xác nhận đăng ký | PATCH | `/api/v1/registrations/{id}` (body `{"status":"confirmed"}`) | 200 OK | 400 (status không hợp lệ), 404 (không có đăng ký), 409 (đăng ký đã huỷ nên không thể xác nhận) |
| Huỷ đăng ký | DELETE | `/api/v1/registrations/{id}` | 204 No Content | 404 (không có đăng ký) |

Ghi chú thiết kế:
- Đăng ký là tài nguyên con của khoá học khi *liệt kê/tạo* (`/courses/{courseId}/registrations`), nhưng khi thao tác trên *một* đăng ký cụ thể thì dùng `/registrations/{id}` vì `id` đã đủ định danh.
- "Xác nhận" là cập nhật một phần trạng thái nên dùng PATCH (không dùng URI chứa động từ như `/confirm`).
- "Huỷ" dùng DELETE; trong CSDL chỉ chuyển `status = 'cancelled'` (xoá mềm) để giữ lịch sử. DELETE là idempotent nên huỷ lần hai vẫn trả 204.

## JSON mẫu cho chức năng tạo đăng ký

Request: `POST /api/v1/courses/2/registrations`

```json
{
  "memberId": 5
}
```

Response thành công — `201 Created`, header `Location: /api/v1/registrations/8`

```json
{
  "id": 8,
  "memberId": 5,
  "courseId": 2,
  "status": "pending"
}
```

Response lỗi trùng đăng ký — `409 Conflict`, `Content-Type: application/problem+json`

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Duplicate registration",
  "status": 409,
  "detail": "Member 1 has already registered for course 2.",
  "instance": "/api/v1/courses/2/registrations"
}
```
