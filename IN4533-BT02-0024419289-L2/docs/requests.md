# Lệnh kiểm thử API (curl)

Chạy sau khi nạp CSDL (`sql/01..03`) và `cd src && dotnet run`. Dữ liệu mẫu: thành viên 5 chưa đăng ký khoá nào.

```bash
# 1. Xem danh sách đăng ký của khoá 2                              -> 200
curl -i http://localhost:5000/api/v1/courses/2/registrations

# 2a. Tạo đăng ký (thành viên 5, khoá 2)                           -> 201 + Location
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" -d '{"memberId": 5}'

# 2b. Tạo lại đúng đăng ký trên                                    -> 409 (Problem Details)
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" -d '{"memberId": 5}'

# 3. Xác nhận đăng ký id=3 (đang pending)                          -> 200
curl -i -X PATCH http://localhost:5000/api/v1/registrations/3 \
  -H "Content-Type: application/json" -d '{"status": "confirmed"}'

# 4. Huỷ đăng ký id=3                                              -> 204
curl -i -X DELETE http://localhost:5000/api/v1/registrations/3

# 5. Khoá học không tồn tại                                        -> 404
curl -i http://localhost:5000/api/v1/courses/999/registrations
```
