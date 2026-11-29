| Chức năng | Method | URI | Mã thành công | Các mã lỗi có thể gặp |
| :--- | :--- | :--- | :--- | :--- |
| Xem danh sách đăng ký của một khóa học | `GET` | `/api/v1/courses/{courseId}/registrations` | `200 OK` | `400 Bad Request`, `404 Not Found` |
| Tạo đăng ký | `POST` | `/api/v1/courses/{courseId}/registrations` | `201 Created` | `400 Bad Request`, `404 Not Found`, `409 Conflict` |
| Xác nhận đăng ký | `PATCH` | `/api/v1/registrations/{registrationId}` | `200 OK` | `400 Bad Request`, `404 Not Found`, `409 Conflict` |
| Hủy đăng ký | `PATCH` | `/api/v1/registrations/{registrationId}` | `200 OK` | `400 Bad Request`, `404 Not Found`, `409 Conflict`

**Phân biệt xác nhận và hủy**
- Khi xác nhận đăng ký, gửi PATCH /api/v1/registrations/{registrationId} với thân JSON {"status": "confirmed"}.

- Khi hủy đăng ký, gửi PATCH /api/v1/registrations/{registrationId} với thân JSON {"status": "cancelled"}.

- Các mã lỗi thường gặp: 400 Bad Request (tham số/JSON không hợp lệ hoặc trạng thái không đúng), 404 Not Found (không tìm thấy khóa học hoặc phiếu đăng ký), 409 Conflict (đăng ký trùng (member_id, course_id) hoặc chuyển trạng thái không hợp lệ).

## Tạo đăng ký khóa học
POST /api/v1/courses/2/registrations
{ "memberId": 3 }

201 Created
{ "id": 7, "memberId": 3, "courseId": 2, "status": "pending" }

409 Conflict  (application/problem+json)
{
  "type": "https://eduhub.local/problems/duplicate-registration",
  "title": "Conflict",
  "status": 409,
  "detail": "Member 3 has already registered for course 2."
}