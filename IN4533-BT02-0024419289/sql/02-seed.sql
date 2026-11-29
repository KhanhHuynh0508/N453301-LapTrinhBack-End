-- sql/02-seed.sql
INSERT INTO members (full_name, email) VALUES
    ('Nguyen Thi Bich Tram', 'Tram.nguyen@example.com'),
    ('Huynh Uyen Khanh', 'Khanh.huynh@example.com'),
    ('Le Hoai Nam', 'Nam.le@example.com'),
    ('Ngo Nhut Thoai', 'Thoai.tran@example.com'); -- Thành viên này sẽ chưa có đăng ký nào

INSERT INTO courses (title, capacity) VALUES
    ('Lap trinh Back End', 30),
    ('Co so du lieu PostgreSQL', 25),
    ('Thiet ke va tich hop giao dien', 30);

-- 6 phiếu đăng ký: đủ pending, confirmed, cancelled
INSERT INTO registrations (member_id, course_id, status) VALUES
    (1, 1, 'confirmed'),
    (1, 2, 'pending'),
    (2, 1, 'confirmed'),
    (2, 3, 'cancelled'),
    (3, 1, 'pending'),
    (3, 2, 'confirmed');