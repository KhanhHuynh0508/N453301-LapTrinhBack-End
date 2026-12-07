-- sql/01-schema.sql
CREATE TABLE members (
  id        INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  full_name VARCHAR(100) NOT NULL,
  email     VARCHAR(150) NOT NULL UNIQUE
);

-- bt02-1.2: courses
CREATE TABLE courses (
  id       INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  title    VARCHAR(150) NOT NULL,
  capacity INT NOT NULL CHECK (capacity > 0)
);

-- bt02-1.2: registrations (quan hệ nhiều-nhiều giữa members và courses)
CREATE TABLE registrations (
  id        INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  member_id INT NOT NULL REFERENCES members(id),
  course_id INT NOT NULL REFERENCES courses(id),
  status    VARCHAR(20) NOT NULL DEFAULT 'pending'
            CHECK (status IN ('pending', 'confirmed', 'cancelled')),
  CONSTRAINT uq_registrations_member_course UNIQUE (member_id, course_id)
);
