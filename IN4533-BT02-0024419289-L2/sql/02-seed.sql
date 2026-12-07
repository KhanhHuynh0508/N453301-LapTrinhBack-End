-- sql/02-seed.sql
-- bt02-1.3: 5 members, 4 courses, 7 registrations (đủ 3 trạng thái).
-- Member id=5 (Hoàng Văn E) chưa đăng ký khoá nào; khoá id=4 chưa có ai đăng ký (để thấy LEFT JOIN).
INSERT INTO members (full_name, email) VALUES
  ('Nguyễn Văn A', 'a@example.com'),
  ('Trần Thị B',   'b@example.com'),
  ('Lê Văn C',     'c@example.com'),
  ('Phạm Thị D',   'd@example.com'),
  ('Hoàng Văn E',  'e@example.com');

INSERT INTO courses (title, capacity) VALUES
  ('Lập trình Back End', 40),
  ('Cơ sở dữ liệu',      50),
  ('Cloud Computing',    30),
  ('Trí tuệ nhân tạo',   25);

INSERT INTO registrations (member_id, course_id, status) VALUES
  (1, 1, 'confirmed'),
  (2, 1, 'confirmed'),
  (3, 1, 'pending'),
  (1, 2, 'pending'),
  (2, 2, 'cancelled'),
  (4, 2, 'confirmed'),
  (3, 3, 'cancelled');
