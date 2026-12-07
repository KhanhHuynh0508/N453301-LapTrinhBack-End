-- sql/03-queries.sql

-- (a) Họ tên + tên khoá học của mọi đăng ký 'confirmed', sắp theo tên.
SELECT m.full_name, c.title
FROM registrations r
JOIN members m ON m.id = r.member_id
JOIN courses c ON c.id = r.course_id
WHERE r.status = 'confirmed'
ORDER BY m.full_name;

-- (b) Số đăng ký của mỗi khoá, kể cả khoá chưa có đăng ký nào.
SELECT c.title, COUNT(r.id) AS so_dang_ky
FROM courses c
LEFT JOIN registrations r ON r.course_id = c.id
GROUP BY c.id, c.title;
-- Giải thích: LEFT JOIN giữ lại mọi khoá học (kể cả khoá chưa có đăng ký, COUNT = 0);
-- JOIN thường sẽ loại các khoá đó khỏi kết quả.

-- (c) Thành viên chưa đăng ký khoá nào.
SELECT m.id, m.full_name
FROM members m
LEFT JOIN registrations r ON r.member_id = m.id
WHERE r.id IS NULL;
-- Cách khác: WHERE NOT EXISTS (SELECT 1 FROM registrations r WHERE r.member_id = m.id)
