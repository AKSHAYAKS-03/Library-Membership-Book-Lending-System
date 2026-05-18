-- ======================================================================
-- COMMUNITY LIBRARY SYSTEM - COMPLETE DATABASE SETUP & SEED SCRIPT
-- ======================================================================

-- 1. DROP EXISTING TABLES (In correct order of dependencies)
DROP TABLE IF EXISTS fine_payments CASCADE;
DROP TABLE IF EXISTS borrowings CASCADE;
DROP TABLE IF EXISTS book_copies CASCADE;
DROP TABLE IF EXISTS books CASCADE;
DROP TABLE IF EXISTS book_categories CASCADE;
DROP TABLE IF EXISTS accounts CASCADE;
DROP TABLE IF EXISTS members CASCADE;

-- 2. CREATE TABLE: members
CREATE TABLE members (
    member_id SERIAL PRIMARY KEY,
    member_name VARCHAR(150) NOT NULL,
    email VARCHAR(255) NOT NULL UNIQUE,
    phone_number VARCHAR(10) NOT NULL,
    membership_type INT NOT NULL, -- 0 = Basic, 1 = Premium, 2 = Student
    membership_status INT NOT NULL, -- 0 = Active, 1 = Inactive
    date_created TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 3. CREATE TABLE: accounts
CREATE TABLE accounts (
    account_id SERIAL PRIMARY KEY,
    member_id INT UNIQUE REFERENCES members(member_id) ON DELETE CASCADE,
    username VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    role INT NOT NULL -- 0 = Admin, 1 = Member
);

-- 4. CREATE TABLE: book_categories
CREATE TABLE book_categories (
    category_id SERIAL PRIMARY KEY,
    category_name VARCHAR(100) NOT NULL UNIQUE
);

-- 5. CREATE TABLE: books
CREATE TABLE books (
    book_id SERIAL PRIMARY KEY,
    category_id INT NOT NULL REFERENCES book_categories(category_id) ON DELETE RESTRICT,
    title VARCHAR(200) NOT NULL,
    author VARCHAR(150) NOT NULL,
    description VARCHAR(1000),
    date_created TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 6. CREATE TABLE: book_copies
CREATE TABLE book_copies (
    copy_id SERIAL PRIMARY KEY,
    book_id INT NOT NULL REFERENCES books(book_id) ON DELETE CASCADE,
    copy_status VARCHAR(50) NOT NULL DEFAULT 'Available', -- 'Available', 'Borrowed', 'Damaged', 'Lost'
    date_added TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 7. CREATE TABLE: borrowings
CREATE TABLE borrowings (
    borrow_id SERIAL PRIMARY KEY,
    member_id INT NOT NULL REFERENCES members(member_id) ON DELETE RESTRICT,
    book_id INT NOT NULL REFERENCES books(book_id) ON DELETE RESTRICT,
    copy_id INT NOT NULL REFERENCES book_copies(copy_id) ON DELETE RESTRICT,
    borrowed_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    due_date TIMESTAMPTZ NOT NULL,
    return_date TIMESTAMPTZ,
    borrowing_status VARCHAR(50) NOT NULL DEFAULT 'Active' -- 'Active', 'Returned'
);

-- 8. CREATE TABLE: fine_payments
CREATE TABLE fine_payments (
    fine_id SERIAL PRIMARY KEY,
    borrow_id INT NOT NULL UNIQUE REFERENCES borrowings(borrow_id) ON DELETE CASCADE,
    member_id INT NOT NULL REFERENCES members(member_id) ON DELETE RESTRICT,
    amount NUMERIC(10,2) NOT NULL DEFAULT 0.00 CHECK (amount >= 0),
    paid_status VARCHAR(50) NOT NULL DEFAULT 'Unpaid', -- 'Unpaid', 'Paid'
    date_created TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    date_paid TIMESTAMPTZ
);

-- 9. CREATE PostgreSQL CUSTOM FUNCTIONS

-- Function 9.1: calculate_member_fine
CREATE OR REPLACE FUNCTION calculate_member_fine(p_member_id INT)
RETURNS NUMERIC(10,2)
LANGUAGE sql
AS $$
    SELECT COALESCE(SUM(fp.amount), 0)::NUMERIC(10,2)
    FROM fine_payments fp
    WHERE fp.member_id = $1 AND fp.paid_status = 'Unpaid';
$$;

-- Function 9.2: get_available_books_by_category
CREATE OR REPLACE FUNCTION get_available_books_by_category(p_category_id INT)
RETURNS TABLE (
    copy_id INT,
    book_id INT,
    title VARCHAR,
    author VARCHAR,
    category_id INT,
    category_name VARCHAR,
    copy_status VARCHAR,
    date_added TIMESTAMPTZ
)
LANGUAGE sql
AS $$
    SELECT bc.copy_id, b.book_id, b.title, b.author, c.category_id, c.category_name, bc.copy_status, bc.date_added
    FROM book_copies bc
    INNER JOIN books b ON b.book_id = bc.book_id
    INNER JOIN book_categories c ON c.category_id = b.category_id
    WHERE c.category_id = $1 AND bc.copy_status = 'Available'
    ORDER BY b.title, bc.copy_id;
$$;

-- Function 9.3: get_member_borrowing_summary
CREATE OR REPLACE FUNCTION get_member_borrowing_summary(p_member_id INT)
RETURNS TABLE (
    member_id INT,
    active_borrowings INT,
    returned_borrowings INT,
    total_fine NUMERIC(10,2)
)
LANGUAGE sql
AS $$
    SELECT
        m.member_id,
        COALESCE((
            SELECT COUNT(*)
            FROM borrowings bo
            WHERE bo.member_id = m.member_id AND bo.borrowing_status = 'Active'
        ), 0)::INT AS active_borrowings,
        COALESCE((
            SELECT COUNT(*)
            FROM borrowings bo
            WHERE bo.member_id = m.member_id AND bo.borrowing_status = 'Returned'
        ), 0)::INT AS returned_borrowings,
        COALESCE((
            SELECT SUM(fp.amount)
            FROM fine_payments fp
            WHERE fp.member_id = m.member_id
        ), 0)::NUMERIC(10,2) AS total_fine
    FROM members m
    WHERE m.member_id = $1
    LIMIT 1;
$$;

-- 10. INSERT SEED DATA FOR DEMONSTRATION & TESTING

-- Seed Categories
INSERT INTO book_categories (category_name) VALUES
('Computer Science'),
('Fiction'),
('Biography');

-- Seed Books
INSERT INTO books (category_id, title, author, description) VALUES
(1, 'Clean Code', 'Robert C. Martin', 'A Handbook of Agile Software Craftsmanship'),
(1, 'Designing Data-Intensive Applications', 'Martin Kleppmann', 'The Big Ideas Behind Reliable Software'),
(2, 'The Great Gatsby', 'F. Scott Fitzgerald', 'A classic fiction masterpiece'),
(3, 'Steve Jobs', 'Walter Isaacson', 'The exclusive biography of Steve Jobs');

-- Seed Book Copies
INSERT INTO book_copies (book_id, copy_status) VALUES
(1, 'Available'),
(1, 'Available'),
(2, 'Available'),
(3, 'Available'),
(4, 'Available');

-- Seed Members
INSERT INTO members (member_name, email, phone_number, membership_type, membership_status) VALUES
('Admin User', 'admin@library.com', '9999999999', 1, 0), -- Premium
('Kumar', 'k@library.com', '9876543210', 2, 0), -- Student
('Basic Member', 'basic@library.com', '9888888888', 0, 0), -- Basic
('Inactive Member', 'inactive@library.com', '9777777777', 0, 1); -- Inactive

-- Seed Accounts
INSERT INTO accounts (member_id, username, password, role) VALUES
(1, 'admin', 'admin123', 0)

