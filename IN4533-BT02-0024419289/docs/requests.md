# Kiểm thử API bằng curl

## 1. Xem danh sách đăng ký của khóa học (Dự kiến: 200 OK)
curl -i http://localhost:5000/api/v1/courses/2/registrations


## 2. Tạo đăng ký mới (Dự kiến: 201 Created)
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 4}'


## 3. Tạo đăng ký trùng (Dự kiến: 409 Conflict - application/problem+json)
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 4}'

## 4. Xác nhận đăng ký (Dự kiến: 200 OK)
curl -i -X PATCH http://localhost:5000/api/v1/registrations/1 \
  -H "Content-Type: application/json" \
  -d '{"status": "confirmed"}'

## 5. Hủy đăng ký (Dự kiến: 200 OK)
curl -i -X PATCH http://localhost:5000/api/v1/registrations/1 \
  -H "Content-Type: application/json" \
  -d '{"status": "cancelled"}'

## 6. Kiểm thử khóa học không tồn tại (Dự kiến: 404 Not Found)
curl -i http://localhost:5000/api/v1/courses/999/registrations
